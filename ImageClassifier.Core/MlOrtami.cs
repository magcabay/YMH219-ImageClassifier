using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Transforms.Image;
using Microsoft.ML.Transforms.Onnx;

namespace ImageClassifier.Core
{
    internal static class MlOrtami
    {
        public static MLContext Olustur()
        {
            MLContext ml = new MLContext(seed: 219);

            // kayıtlı model yüklenirken görüntü ve ONNX dönüştürücüleri tanınsın
            ml.ComponentCatalog.RegisterAssembly(typeof(ImageLoadingTransformer).Assembly);
            ml.ComponentCatalog.RegisterAssembly(typeof(OnnxTransformer).Assembly);

            return ml;
        }
    }
}
