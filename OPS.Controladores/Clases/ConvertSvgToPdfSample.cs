using System;
using System.Collections;
using System.IO;
using System.Threading.Tasks;

using SkiaSharp;
using Svg;
using Svg.Skia;
using Libreria.Enumeradores;
namespace OPS.Controladores.Clases
{
    [Preserve(AllMembers = true)]
    public class CreatePdfSample : SampleBase
    {
        private string path;
        private bool isSupported = true;
        TipoDocumento TDocumento = TipoDocumento.SVG;

        [Preserve]
        public CreatePdfSample()
        {
        }

        public void Cargar(byte[] svg, TipoDocumento tipoDocumento)
        {
            SVG = svg;
            TDocumento = tipoDocumento;
        }
        byte[] SVG;
        protected override async Task OnInit()
        {
            await base.OnInit();

            // create the folder for this sample
            var root = SamplesManager.EnsureTempDataDirectory("CreatePdfSample");
            path = Path.Combine(root, $"{Guid.NewGuid():N}.pdf");
        }

        public override string Title => "Create PDF Document";

        public override SampleCategories Category => SampleCategories.Documents;

        protected override void OnDrawSample(SKCanvas canvas, int width, int height)
        {
            canvas.Clear(SKColors.White);
  
            GenerateDocument();

            using var paint = new SKPaint
            {
                TextSize = 60.0f,
                IsAntialias = true,
                Color = 0xFF9CAFB7,
                StrokeWidth = 3,
                TextAlign = SKTextAlign.Center
            };

            canvas.DrawText(isSupported ? "tap to open PDF" : "Oops! No PDF support!", width / 2f, height / 3, paint);
        }


        SKCanvas Canvas { get; set; }


        private void ConvertSvgToPdf()
        {
     
        }

        public MemoryStream PDF;

        private void GenerateDocument()
        {

            if (!isSupported || (isSupported && File.Exists(path)))
                return;

            var metadata = new SKDocumentPdfMetadata
            {
                Author = "Cool Developer",
                Creation = DateTime.Now,
                Creator = "Cool Developer Library",
                Keywords = "SkiaSharp, Sample, PDF, Developer, Library",
                Modified = DateTime.Now,
                Producer = "SkiaSharp",
                Subject = "SkiaSharp Sample PDF",
                Title = "Sample PDF",
            };
            PDF = new MemoryStream();
            using var document = SKDocument.CreatePdf(PDF, metadata);
            
            if (document == null)
            {
                isSupported = false;
                return;
            }

            using var paint = new SKPaint
            {
                TextSize = 64.0f,
                IsAntialias = true,
                Color = 0xFF9CAFB7,
                IsStroke = true,
                StrokeWidth = 3,
                TextAlign = SKTextAlign.Center
            };

            var pageWidth = Documento.ObtenerTamano().ancho;
            var pageHeight = Documento.ObtenerTamano().alto;

            ConvertSvgToPdf();

            //// Ruta del archivo SVG de entrada
            //string inputSvgPath = "E:\\Rendszer\\Desktop\\TACTO\\OPS\\Algoritmo1.svg";

            try
            {
                //// Leer el contenido SVG del archivo
                //string svgContent = File.ReadAllText(inputSvgPath);

                // Crear un objeto SKSvg
                var svg = new Svg.Skia.SKSvg();

                //// Cargar el contenido SVG desde el flujo (Stream)
                //using (var inputStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(svgContent)))
                //{
                //    svg.Load(inputStream);

                //}

                // Crear un flujo de memoria (MemoryStream) a partir del arreglo de bytes
                // Crear un flujo (Stream) a partir del arreglo de bytes
                Stream stream = new MemoryStream(SVG);
                svg.Load(stream);

                // Configurar las dimensiones del lienzo (canvas) si es necesario
                int canvasWidth = Documento.ObtenerTamano().ancho;
                int canvasHeight = Documento.ObtenerTamano().alto;

                // Crear un objeto SKSurface y SKCanvas
                using (var surface = SKSurface.Create(new SKImageInfo(canvasWidth, canvasHeight)))


                using (var canvas = surface.Canvas)
                {
                    // Dibujar lo que desees en tu SKCanvas
                    canvas.Clear(SKColors.White);
                    //canvas.DrawText("Mi contenido personalizado", 100, 100, paint);

                    // Crear un objeto SKImage a partir de tu SKCanvas
                    using (var image = surface.Snapshot())
                    {
                        // Guardar el SKImage en el documento PDF
                        using (var pdfCanvas = document.BeginPage(pageWidth, pageHeight))
                        {
                            pdfCanvas.DrawImage(image, 0, 0);
                            pdfCanvas.DrawPicture(svg.Picture);
                            Canvas = pdfCanvas;
                            document.EndPage();
                        }
                    }

                    // Dibujar el objeto SKSvg en el canvas

                    //// Guardar el resultado en un archivo de imagen (opcional)
                    //using (var image = surface.Snapshot())
                    //using (var imageStream = File.OpenWrite("output.png"))
                    //{
                    //    image.Encode(SKEncodedImageFormat.Png, 100).SaveTo(imageStream);
                    //}

                    Console.WriteLine("SVG cargado y dibujado en el canvas.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar y dibujar el SVG: {ex.Message}");
            }



            //// draw page 1
            //using (var pdfCanvas = document.BeginPage(pageWidth, pageHeight))
            //{
            //    // draw button
            //    using var nextPagePaint = new SKPaint
            //    {
            //        IsAntialias = true,
            //        TextSize = 16,
            //        Color = SKColors.OrangeRed
            //    };
            //    var nextText = "Next Page >>";
            //    var btn = new SKRect(pageWidth - nextPagePaint.MeasureText(nextText) - 24, 0, pageWidth, nextPagePaint.TextSize + 24);
            //    pdfCanvas.DrawText(nextText, btn.Left + 12, btn.Bottom - 12, nextPagePaint);
            //    // make button link
            //    pdfCanvas.DrawLinkDestinationAnnotation(btn, "next-page");

            //    // draw contents
            //    pdfCanvas.DrawText("...PDF 1/2...", pageWidth / 2, pageHeight / 4, paint);
            //    document.EndPage();
            //}

            //// draw page 2
            //using (var pdfCanvas = document.BeginPage(pageWidth, pageHeight))
            //{
            //    // draw link destintion
            //    pdfCanvas.DrawNamedDestinationAnnotation(SKPoint.Empty, "next-page");

            //    // draw contents
            //    pdfCanvas.DrawText("...PDF 2/2...", pageWidth / 2, pageHeight / 4, paint);
            //    document.EndPage();
            //}

            // end the doc
            document.Close();
            //PDF.Close();
        }

        protected override void OnTapped()
        {
            base.OnTapped();

            // display to the user
            SamplesManager.OnOpenFile(path);
        }
    }
}
