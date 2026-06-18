using UnityEngine;
using Unity.InferenceEngine;
using System.Collections.Generic;

public class GenrePredictorTest : MonoBehaviour
{
    [Header("ONNX Model")]
    public ModelAsset modelAsset;

    [Header("Input Image")]
    public Texture2D imageTexture;

    [Header("Input Audio Mel")]
    public Texture2D audioMelTexture;

    private Worker worker;

    private readonly string[] genres =
    {
        "Action",
        "RPG",
        "Strategy",
        "Sports",
        "Horror",
        "Puzzle",
        "Adventure",
        "Simulation"
    };

    void Start()
    {
        if (modelAsset == null)
        {
            Debug.LogError("Model Asset이 비어있습니다.");
            return;
        }

        if (imageTexture == null)
        {
            Debug.LogError("Image Texture가 비어있습니다.");
            return;
        }

        if (audioMelTexture == null)
        {
            Debug.LogError("Audio Mel Texture가 비어있습니다.");
            return;
        }

        // 모델 로드
        Model model = ModelLoader.Load(modelAsset);

        // Worker 생성
        worker = new Worker(model, BackendType.GPUCompute); // BackendType.CPU

        // 실제 이미지 → Tensor 변환
        Tensor<float> imageTensor = TextureToImageTensor(imageTexture);
        // Mel Specltrogram -> Tensor 변환
        Tensor<float> audioTensor = TextureToMelTensor(audioMelTexture);

        // 랜덤 값 채우기
        FillRandom(imageTensor);
        FillRandom(audioTensor);

        // 입력 설정
        worker.SetInput("image", imageTensor);
        worker.SetInput("audio", audioTensor);

        // 추론 실행
        worker.Schedule();


        // 출력 가져오기
        Tensor<float> outputTensor = worker.PeekOutput("genre_logits") as Tensor<float>;

        // GPU에서 바로 읽을 수 없을 수 있으므로 CPU로 Readback
        Tensor<float> readableOutput = outputTensor.ReadbackAndClone();

        // logits -> sigmoid -> 확률 출력
        Debug.Log("=== Genre Prediction Result ===");

        for (int i = 0; i < genres.Length; i++)
        {
            float logit = readableOutput[i];
            float prob = Sigmoid(logit);

            Debug.Log($"{genres[i]}: {prob:F4}");
        }

        imageTensor.Dispose();
        audioTensor.Dispose();
        readableOutput.Dispose();
    }

    private Tensor<float> TextureToImageTensor(Texture2D source)
    {
        Texture2D resized = ResizeTexture(source, 224, 224);

        Tensor<float> tensor = new Tensor<float>(new TensorShape(1, 3, 224, 224));

        for (int y = 0; y < 224; y++)
        {
            for (int x = 0; x < 224; x++)
            {
                Color pixel = resized.GetPixel(x, y);

                // PyTorch 기준: [B, C, H, W]
                // Unity Color 값은 기본적으로 0~1
                tensor[0, 0, y, x] = (pixel.r - 0.485f) / 0.229f;
                tensor[0, 1, y, x] = (pixel.g - 0.456f) / 0.224f;
                tensor[0, 2, y, x] = (pixel.b - 0.406f) / 0.225f;
            }
        }

        Destroy(resized);

        return tensor;
    }

    private Tensor<float> TextureToMelTensor(Texture2D source)
    {
        Texture2D resized = ResizeTexture(source, 224, 224);

        Tensor<float> tensor = new Tensor<float>(new TensorShape(1, 3, 224, 224));

        for (int y = 0; y < 224; y++)
        {
            for (int x = 0; x < 224; x++)
            {
                Color pixel = resized.GetPixel(x, y);

                // Mel 이미지는 학습 때 0~1 min-max 정규화 후 3채널 repeat만 했으므로
                // Unity에서도 Normalize 없이 0~1 값 그대로 사용
                tensor[0, 0, y, x] = pixel.r;
                tensor[0, 1, y, x] = pixel.g;
                tensor[0, 2, y, x] = pixel.b;
            }
        }

        Destroy(resized);

        return tensor;
    }

    private Texture2D ResizeTexture(Texture2D source, int width, int height)
    {
        RenderTexture rt = RenderTexture.GetTemporary(width, height);
        RenderTexture previous = RenderTexture.active;

        Graphics.Blit(source, rt);
        RenderTexture.active = rt;

        Texture2D result = new Texture2D(width, height, TextureFormat.RGB24, false);
        result.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        result.Apply();

        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(rt);

        return result;
    }


    private void FillRandom(Tensor<float> tensor)
    {
        for (int i = 0; i < tensor.count; i++)
        {
            tensor[i] = UnityEngine.Random.Range(-1f, 1f);
        }
    }

    private float Sigmoid(float x)
    {
        return 1.0f / (1.0f + Mathf.Exp(-x));
    }

    void OnDestroy()
    {
        worker?.Dispose();
    }
}
