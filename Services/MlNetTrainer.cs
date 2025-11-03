using Microsoft.ML;
using Microsoft.ML.Data;

namespace Services;

public class MlNetTrainer
{
    private readonly string _modelPath = "mlnet_model.zip";

    public void TrainSampleModel()
    {
        var mlContext = new MLContext();
        var samples = new List<NoteData>
        {
            new NoteData{ Text = "Patient reports chest pain and shortness of breath", Label = true },
            new NoteData{ Text = "Annual physical exam, no complaints", Label = false },
            new NoteData{ Text = "Complains of headache and dizziness", Label = true },
        };
        var data = mlContext.Data.LoadFromEnumerable(samples);
        var pipeline = mlContext.Transforms.Text.FeaturizeText("Features", nameof(NoteData.Text))
            .Append(mlContext.BinaryClassification.Trainers.LbfgsLogisticRegression());
        var model = pipeline.Fit(data);
        mlContext.Model.Save(model, data.Schema, _modelPath);
    }

    private class NoteData
    {
        public string Text { get; set; } = string.Empty;
        public bool Label { get; set; }
    }
}
