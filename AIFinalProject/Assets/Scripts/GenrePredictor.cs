using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.InferenceEngine;
using SFB;

public enum GenreModelMode
{
    ImageOnlyCNN = 0,
    AudioOnlyCNN,
    ImageAudioCNN,
    AttentionCnnCNN,
    ImageViT,
    AudioAST,
    ConcatViTAST,
    AttentionViTAST,
}

public class GenrePredictor : MonoBehaviour
{
    [Header("ONNX Models")]
    public ModelAsset imageCnnModelAsset;
    public ModelAsset audioCnnModelAsset;
    public ModelAsset concatCnnCnnModelAsset;
    public ModelAsset attentionCnnCnnModelAsset;
    public ModelAsset imageVitModelAsset;
    public ModelAsset audioAstModelAsset;
    public ModelAsset concatVitAstModelAsset;
    public ModelAsset attentionVitAstModelAsset;

    [Header("Mode Dropdown")]
    public TMP_Dropdown modelModeDropdown;

    [Header("Preview UI")]
    public RawImage imagePreview;
    public RawImage melPreview;

    [Header("Input UI")]
    public GameObject imageInputPanel;
    public GameObject melInputPanel;

    [Header("Result Panel")]
    public GameObject resultPanel;
    public TextMeshProUGUI topGenreText;
    public GenreBarUI[] genreBars;

    private Texture2D imageTexture;
    private Texture2D audioMelTexture;

    private Worker imageCnnWorker;
    private Worker audioCnnWorker;
    private Worker concatCnnCnnWorker;
    private Worker attentionCnnCnnWorker;
    private Worker imageVitWorker;
    private Worker audioAstWorker;
    private Worker concatVitAstWorker;
    private Worker attentionVitAstWorker;

    private GenreModelMode currentMode = GenreModelMode.ImageOnlyCNN;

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
        LoadModels();
        SetupDropdown();

        SetMode(GenreModelMode.ImageOnlyCNN);
    }

    private void LoadModels()
    {
        if (imageCnnModelAsset == null)
        {
            Debug.LogError("Image CNN Model Asset이 비어있습니다.");
        }
        else
        {
            Model imageModel = ModelLoader.Load(imageCnnModelAsset);
            imageCnnWorker = new Worker(imageModel, BackendType.CPU);
            Debug.Log("Image CNN 모델 로드 완료");
        }

        if (audioCnnModelAsset == null)
        {
            Debug.LogError("Audio CNN Model Asset이 비어있습니다.");
        }
        else
        {
            Model audioModel = ModelLoader.Load(audioCnnModelAsset);
            audioCnnWorker = new Worker(audioModel, BackendType.CPU);
            Debug.Log("Audio CNN 모델 로드 완료");
        }

        if (concatCnnCnnModelAsset == null)
        {
            Debug.LogError("Concat CNN-CNN Model Asset이 비어있습니다.");
        }
        else
        {
            Model concatModel = ModelLoader.Load(concatCnnCnnModelAsset);
            concatCnnCnnWorker = new Worker(concatModel, BackendType.CPU);
            Debug.Log("Concat CNN-CNN 모델 로드 완료");
        }

        if (attentionCnnCnnModelAsset == null)
        {
            Debug.LogError("Attention CNN-CNN Model Asset이 비어있습니다.");
        }
        else
        {
            Model attentionModel = ModelLoader.Load(attentionCnnCnnModelAsset);
            attentionCnnCnnWorker = new Worker(attentionModel, BackendType.CPU);
            Debug.Log("Attention CNN-CNN 모델 로드 완료");
        }

        if (imageVitModelAsset == null)
        {
            Debug.LogError("Image ViT Model Asset이 비어있습니다.");
        }
        else
        {
            Model imageVitModel = ModelLoader.Load(imageVitModelAsset);
            imageVitWorker = new Worker(imageVitModel, BackendType.CPU);
            Debug.Log("Image ViT 모델 로드 완료");
        }

        if (audioAstModelAsset == null)
        {
            Debug.LogError("Audio AST Model Asset이 비어있습니다.");
        }
        else
        {
            Model audioAstModel = ModelLoader.Load(audioAstModelAsset);
            audioAstWorker = new Worker(audioAstModel, BackendType.CPU);
            Debug.Log("Audio AST 모델 로드 완료");
        }

        if (concatVitAstModelAsset == null)
        {
            Debug.LogError("Concat ViT-AST Model Asset이 비어있습니다.");
        }
        else
        {
            Model concatVitAstModel = ModelLoader.Load(concatVitAstModelAsset);
            concatVitAstWorker = new Worker(concatVitAstModel, BackendType.CPU);
            Debug.Log("Concat ViT-AST 모델 로드 완료");
        }

        if (attentionVitAstModelAsset == null)
        {
            Debug.LogError("Attention ViT-AST Model Asset이 비어있습니다.");
        }
        else
        {
            Model attentionVitAstModel = ModelLoader.Load(attentionVitAstModelAsset);
            attentionVitAstWorker = new Worker(attentionVitAstModel, BackendType.CPU);
            Debug.Log("Attention ViT-AST 모델 로드 완료");
        }
    }


    private void SetupDropdown()
    {
        if (modelModeDropdown == null)
            return;

        modelModeDropdown.ClearOptions();

        modelModeDropdown.AddOptions(new List<string>
        {
            "Image Only CNN",
            "Audio Only CNN",
            "Image + Audio CNN",
            "Attention CNN + CNN",
            "Image ViT",
            "Audio AST",
            "Concat ViT + AST",
            "Attention ViT + AST"
        });

        modelModeDropdown.onValueChanged.AddListener(OnDropdownValueChanged);
        modelModeDropdown.value = 0;
        modelModeDropdown.RefreshShownValue();
    }


    private void OnDropdownValueChanged(int index)
    {
        SetMode((GenreModelMode)index);
    }

    private void SetMode(GenreModelMode mode)
    {
        currentMode = mode;

        switch (currentMode)
        {
            case GenreModelMode.ImageOnlyCNN:
                if (imageInputPanel != null)
                    imageInputPanel.SetActive(true);
                if (melInputPanel != null)
                    melInputPanel.SetActive(false);
                break;

            case GenreModelMode.AudioOnlyCNN:
                if (imageInputPanel != null)
                    imageInputPanel.SetActive(false);
                if (melInputPanel != null)
                    melInputPanel.SetActive(true);
                break;

            case GenreModelMode.ImageAudioCNN:
                if (imageInputPanel != null)
                    imageInputPanel.SetActive(true);
                if (melInputPanel != null)
                    melInputPanel.SetActive(true);
                break;

            case GenreModelMode.AttentionCnnCNN:
                if (imageInputPanel != null)
                    imageInputPanel.SetActive(true);
                if (melInputPanel != null)
                    melInputPanel.SetActive(true);
                break;

            case GenreModelMode.ImageViT:
                if (imageInputPanel != null)
                    imageInputPanel.SetActive(true);
                if (melInputPanel != null)
                    melInputPanel.SetActive(false);
                break;

            case GenreModelMode.AudioAST:
                if (imageInputPanel != null)
                    imageInputPanel.SetActive(false);
                if (melInputPanel != null)
                    melInputPanel.SetActive(true);
                break;

            case GenreModelMode.ConcatViTAST:
                if (imageInputPanel != null)
                    imageInputPanel.SetActive(true);
                if (melInputPanel != null)
                    melInputPanel.SetActive(true);
                break;

            case GenreModelMode.AttentionViTAST:
                if (imageInputPanel != null)
                    imageInputPanel.SetActive(true);
                if (melInputPanel != null)
                    melInputPanel.SetActive(true);
                break;
        }
    }

    public void SelectImageFile()
    {
        ExtensionFilter[] extensions =
       {
            new ExtensionFilter("Image Files", "png", "jpg", "jpeg")
        };

        string[] paths = StandaloneFileBrowser.OpenFilePanel(
            "Select Cover Image",
            "",
            extensions,
            false
        );

        if (paths == null || paths.Length == 0 || string.IsNullOrEmpty(paths[0]))
            return;

        Texture2D loadedTexture = LoadTextureFromPath(paths[0]);

        if (loadedTexture == null)
        {
            return;
        }

        if (imageTexture != null)
            Destroy(imageTexture);

        imageTexture = loadedTexture;

        if (imagePreview != null)
            imagePreview.texture = imageTexture;

    }

    public void SelectMelFile()
    {
        ExtensionFilter[] extensions =
        {
            new ExtensionFilter("Image Files", "png", "jpg", "jpeg")
        };

        string[] paths = StandaloneFileBrowser.OpenFilePanel(
            "Select Mel Spectrogram Image",
            "",
            extensions,
            false
        );

        if (paths == null || paths.Length == 0 || string.IsNullOrEmpty(paths[0]))
            return;

        Texture2D loadedTexture = LoadTextureFromPath(paths[0]);

        if (loadedTexture == null)
        {
            return;
        }

        if (audioMelTexture != null)
            Destroy(audioMelTexture);

        audioMelTexture = loadedTexture;

        if (melPreview != null)
            melPreview.texture = audioMelTexture;
    }

    public void Predict()
    {
        switch (currentMode)
        {
            case GenreModelMode.ImageOnlyCNN:
                PredictImageOnlyCNN();
                break;

            case GenreModelMode.AudioOnlyCNN:
                PredictAudioOnlyCNN();
                break;

            case GenreModelMode.ImageAudioCNN:
                PredictImageAudioCNN();
                break;

            case GenreModelMode.AttentionCnnCNN:
                PredictAttentionCnnCNN();
                break;

            case GenreModelMode.ImageViT:
                PredictImageViT();
                break;

            case GenreModelMode.AudioAST:
                PredictAudioAST();
                break;

            case GenreModelMode.ConcatViTAST:
                PredictConcatViTAST();
                break;

            case GenreModelMode.AttentionViTAST:
                PredictAttentionViTAST();
                break;
        }
    }

    private void PredictImageOnlyCNN()
    {
        if (imageCnnWorker == null)
        {
            return;
        }

        if (imageTexture == null)
        {
            return;
        }

        Tensor<float> imageTensor = null;
        Tensor<float> readableOutput = null;

        try
        {
            imageTensor = TextureToImageTensor(imageTexture);

            imageCnnWorker.SetInput("image", imageTensor);
            imageCnnWorker.Schedule();

            Tensor<float> outputTensor = imageCnnWorker.PeekOutput("genre_logits") as Tensor<float>;

            if (outputTensor == null)
            {
                return;
            }

            readableOutput = outputTensor.ReadbackAndClone();

            string result = BuildResultText(readableOutput, "Image Only CNN");
            ShowResultPanel(readableOutput);
        }
        finally
        {
            imageTensor?.Dispose();
            readableOutput?.Dispose();
        }
    }

    private void PredictAudioOnlyCNN()
    {
        if (audioCnnWorker == null)
        {
            return;
        }

        if (audioMelTexture == null)
        {
            return;
        }

        Tensor<float> audioTensor = null;
        Tensor<float> readableOutput = null;

        try
        {
            audioTensor = TextureToMelTensor(audioMelTexture);

            audioCnnWorker.SetInput("audio", audioTensor);
            audioCnnWorker.Schedule();

            Tensor<float> outputTensor = audioCnnWorker.PeekOutput("genre_logits") as Tensor<float>;

            if (outputTensor == null)
            {
                return;
            }

            readableOutput = outputTensor.ReadbackAndClone();

            string result = BuildResultText(readableOutput, "Audio Only CNN");
            ShowResultPanel(readableOutput);
        }
        finally
        {
            audioTensor?.Dispose();
            readableOutput?.Dispose();
        }
    }

    private void PredictImageAudioCNN()
    {
        if (concatCnnCnnWorker == null)
        {
            return;
        }

        if (imageTexture == null)
        {
            return;
        }

        if (audioMelTexture == null)
        {
            return;
        }

        Tensor<float> imageTensor = null;
        Tensor<float> audioTensor = null;
        Tensor<float> readableOutput = null;

        try
        {
            imageTensor = TextureToImageTensor(imageTexture);
            audioTensor = TextureToMelTensor(audioMelTexture);

            concatCnnCnnWorker.SetInput("image", imageTensor);
            concatCnnCnnWorker.SetInput("audio", audioTensor);

            concatCnnCnnWorker.Schedule();

            Tensor<float> outputTensor = concatCnnCnnWorker.PeekOutput("genre_logits") as Tensor<float>;

            if (outputTensor == null)
            {
                return;
            }

            readableOutput = outputTensor.ReadbackAndClone();

            string result = BuildResultText(readableOutput, "Image + Audio CNN");
            ShowResultPanel(readableOutput);
        }
        finally
        {
            imageTensor?.Dispose();
            audioTensor?.Dispose();
            readableOutput?.Dispose();
        }
    }

    private void PredictAttentionCnnCNN()
    {
        if (attentionCnnCnnWorker == null)
        {
            return;
        }

        if (imageTexture == null)
        {
            return;
        }

        if (audioMelTexture == null)
        {
            return;
        }

        Tensor<float> imageTensor = null;
        Tensor<float> audioTensor = null;
        Tensor<float> readableOutput = null;

        try
        {
            imageTensor = TextureToImageTensor(imageTexture);
            audioTensor = TextureToMelTensor(audioMelTexture);

            attentionCnnCnnWorker.SetInput("image", imageTensor);
            attentionCnnCnnWorker.SetInput("audio", audioTensor);

            attentionCnnCnnWorker.Schedule();

            Tensor<float> outputTensor = attentionCnnCnnWorker.PeekOutput("genre_logits") as Tensor<float>;

            if (outputTensor == null)
            {
                return;
            }

            readableOutput = outputTensor.ReadbackAndClone();

            ShowResultPanel(readableOutput);
        }
        finally
        {
            imageTensor?.Dispose();
            audioTensor?.Dispose();
            readableOutput?.Dispose();
        }
    }

    private void PredictImageViT()
    {
        if (imageVitWorker == null)
        {
            return;
        }

        if (imageTexture == null)
        {
            return;
        }

        Tensor<float> imageTensor = null;
        Tensor<float> readableOutput = null;

        try
        {
            imageTensor = TextureToImageTensor(imageTexture);

            imageVitWorker.SetInput("image", imageTensor);
            imageVitWorker.Schedule();

            Tensor<float> outputTensor = imageVitWorker.PeekOutput("genre_logits") as Tensor<float>;

            if (outputTensor == null)
            {
                return;
            }

            readableOutput = outputTensor.ReadbackAndClone();

            ShowResultPanel(readableOutput);
        }
        finally
        {
            imageTensor?.Dispose();
            readableOutput?.Dispose();
        }
    }

    private void PredictAudioAST()
    {
        if (audioAstWorker == null)
        {
            return;
        }

        if (audioMelTexture == null)
        {
            return;
        }

        Tensor<float> audioTensor = null;
        Tensor<float> readableOutput = null;

        try
        {
            audioTensor = TextureToAstTensor(audioMelTexture);

            audioAstWorker.SetInput("audio", audioTensor);
            audioAstWorker.Schedule();

            Tensor<float> outputTensor = audioAstWorker.PeekOutput("genre_logits") as Tensor<float>;

            if (outputTensor == null)
            {
                return;
            }

            readableOutput = outputTensor.ReadbackAndClone();

            ShowResultPanel(readableOutput);
        }
        finally
        {
            audioTensor?.Dispose();
            readableOutput?.Dispose();
        }
    }

    private void PredictConcatViTAST()
    {
        if (concatVitAstWorker == null)
        {
            return;
        }

        if (imageTexture == null)
        {
            return;
        }

        if (audioMelTexture == null)
        {
            return;
        }

        Tensor<float> imageTensor = null;
        Tensor<float> audioTensor = null;
        Tensor<float> readableOutput = null;

        try
        {
            imageTensor = TextureToImageTensor(imageTexture);
            audioTensor = TextureToAstTensor(audioMelTexture);

            concatVitAstWorker.SetInput("image", imageTensor);
            concatVitAstWorker.SetInput("audio", audioTensor);

            concatVitAstWorker.Schedule();

            Tensor<float> outputTensor = concatVitAstWorker.PeekOutput("genre_logits") as Tensor<float>;

            if (outputTensor == null)
            {
                return;
            }

            readableOutput = outputTensor.ReadbackAndClone();

            ShowResultPanel(readableOutput);
        }
        finally
        {
            imageTensor?.Dispose();
            audioTensor?.Dispose();
            readableOutput?.Dispose();
        }
    }

    private void PredictAttentionViTAST()
    {
        if (attentionVitAstWorker == null)
        {
            return;
        }

        if (imageTexture == null)
        {
            return;
        }

        if (audioMelTexture == null)
        {
            return;
        }

        Tensor<float> imageTensor = null;
        Tensor<float> audioTensor = null;
        Tensor<float> readableOutput = null;

        try
        {
            imageTensor = TextureToImageTensor(imageTexture);
            audioTensor = TextureToAstTensor(audioMelTexture);

            attentionVitAstWorker.SetInput("image", imageTensor);
            attentionVitAstWorker.SetInput("audio", audioTensor);

            attentionVitAstWorker.Schedule();

            Tensor<float> outputTensor = attentionVitAstWorker.PeekOutput("genre_logits") as Tensor<float>;

            if (outputTensor == null)
            {
                Debug.LogWarning("Failed to get genre_logits from Attention ViT-AST.");
                return;
            }

            readableOutput = outputTensor.ReadbackAndClone();

            ShowResultPanel(readableOutput);
        }
        finally
        {
            imageTensor?.Dispose();
            audioTensor?.Dispose();
            readableOutput?.Dispose();
        }
    }

    private string BuildResultText(Tensor<float> output, string modelName)
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine("=== Genre Prediction Result ===");
        sb.AppendLine($"Model: {modelName}");
        sb.AppendLine();

        float threshold = 0.5f;
        bool hasPrediction = false;

        sb.AppendLine("[Predicted Genres]");

        for (int i = 0; i < genres.Length; i++)
        {
            float prob = Sigmoid(output[i]);

            if (prob >= threshold)
            {
                sb.AppendLine($"{genres[i]} : {prob:F4}");
                hasPrediction = true;
            }
        }

        if (!hasPrediction)
        {
            sb.AppendLine("There aren't genres over 0.5");
        }

        sb.AppendLine();
        sb.AppendLine("[All Probabilities]");

        for (int i = 0; i < genres.Length; i++)
        {
            float prob = Sigmoid(output[i]);
            sb.AppendLine($"{genres[i]} : {prob:F4}");
        }

        return sb.ToString();
    }

    private Texture2D LoadTextureFromPath(string path)
    {
        if (!File.Exists(path))
        {
            Debug.LogError($"파일이 존재하지 않습니다: {path}");
            return null;
        }

        byte[] bytes = File.ReadAllBytes(path);

        Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);

        bool success = texture.LoadImage(bytes);

        if (!success)
        {
            Destroy(texture);
            return null;
        }

        texture.Apply();

        return texture;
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

                // 표지 이미지 전처리
                // 학습 코드:
                // Resize(224,224) -> ToTensor() -> Normalize(ImageNet mean/std)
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

                // Mel 이미지 전처리
                // 학습 코드:
                // mel_db min-max normalization -> interpolate(224,224) -> repeat(3,1,1)
                // 따라서 ImageNet Normalize 적용 X
                tensor[0, 0, y, x] = pixel.r;
                tensor[0, 1, y, x] = pixel.g;
                tensor[0, 2, y, x] = pixel.b;
            }
        }

        Destroy(resized);

        return tensor;
    }

    private Tensor<float> TextureToAstTensor(Texture2D source)
    {
        int height = 1024;
        int width = 128;

        Texture2D resized = ResizeTexture(source, width, height);

        Tensor<float> tensor = new Tensor<float>(new TensorShape(1, height, width));

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Color pixel = resized.GetPixel(x, y);

                // AST 입력은 단일 Mel Spectrogram 값이므로 r 채널만 사용
                tensor[0, y, x] = pixel.r;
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

    private float Sigmoid(float x)
    {
        return 1.0f / (1.0f + Mathf.Exp(-x));
    }

    private void OnDestroy()
    {
        imageCnnWorker?.Dispose();
        audioCnnWorker?.Dispose();
        concatCnnCnnWorker?.Dispose();
        attentionCnnCnnWorker?.Dispose();
        imageVitWorker?.Dispose();
        audioAstWorker?.Dispose();
        concatVitAstWorker?.Dispose();
        attentionVitAstWorker?.Dispose();

        if (imageTexture != null)
            Destroy(imageTexture);

        if (audioMelTexture != null)
            Destroy(audioMelTexture);
    }

    private void ShowResultPanel(Tensor<float> output)
    {
        if (resultPanel != null)
            resultPanel.SetActive(true);

        float[] probs = new float[genres.Length];

        float maxProb = -1f;
        int maxIndex = 0;

        for (int i = 0; i < genres.Length; i++)
        {
            probs[i] = Sigmoid(output[i]);

            if (probs[i] > maxProb)
            {
                maxProb = probs[i];
                maxIndex = i;
            }
        }

        if (topGenreText != null)
        {
            topGenreText.text = $"Top Genre: {genres[maxIndex]} ({maxProb * 100f:F1}%)";
        }

        float threshold = 0.5f;

        if (genreBars != null)
        {
            for (int i = 0; i < genreBars.Length && i < genres.Length; i++)
            {
                if (genreBars[i] != null)
                {
                    bool isTop = i == maxIndex;
                    bool isOverThreshold = probs[i] >= threshold;

                    genreBars[i].SetValue(
                        genres[i],
                        probs[i],
                        isTop,
                        isOverThreshold
                    );
                }
            }
        }
    }
    public void CloseResultPanel()
    {
        if (resultPanel != null)
            resultPanel.SetActive(false);
    }
}
