
using Libreria.Clases;
using Libreria.Firebase;
using OPS.Controladores.Clases;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;
using System.Reflection;
using SkiaSharp;
using System.Text;
using Libreria.Enumeradores;
using System.Net.Security;
using System.Text.RegularExpressions;
using System.Dynamic;

namespace OPS.Controladores.Controllers
{
    [ApiController]
    public class AlgoritmoController : ControllerBase
    {
        [HttpPost]
        [Route("api/Algoritmo")]
        public async Task<ActionResult<List<Algoritmo>>> MiMetodoGet()
        {
            Conexion conectar = new Conexion();
            var algoritmos = await conectar.CargarTodoAsync();
            return Ok(algoritmos);
        }

        [HttpGet]
        [Route("api/AlgoritmoOffline")]
        public async Task<ActionResult<string>> AlgoritmoOffline()
        {
            Conexion conectar = new Conexion();
            var algoritmos = await conectar.CargarTodoJSONRaw();
            return Ok(algoritmos);
        }
        //nuevo metodo de actualizacion 

        [HttpGet]
        [Route("api/ImagenSVGPrueba/{grafico}/{idioma}")]
        public async Task<ActionResult<string>> ImagenSVGPrueba(string grafico, string idioma)
        {
            XDocument svgDocument = new XDocument();
            svgDocument = await CrearDocumentoSVGAsync(grafico, idioma, TipoDocumento.SVG);

            try
            {
                string svgXmlString = svgDocument.ToString();
                svgXmlString = svgXmlString.Replace("xmlns=\"\"", "");

                XDocument svgDocument1 = XDocument.Parse(svgXmlString);

                using (MemoryStream outputStream = new MemoryStream())
                {
                    svgDocument1.Save(outputStream);
                    Console.WriteLine(svgDocument1.ToString());
                    outputStream.Seek(0, SeekOrigin.Begin);
                    var svgBytes = outputStream.ToArray();
                    return File(svgBytes, "image/svg+xml");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        byte[] StreamToBytes(Stream stream)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                stream.CopyTo(memoryStream);
                return memoryStream.ToArray();
            }
        }


        [HttpGet]
        [Route("api/ExportarSVGaPDF/{grafico}/{idioma}")]
        public async Task<ActionResult<string>> ExportarSVGaPDF(string grafico, string idioma)
        {



            //Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            XDocument svgDocument = await CrearDocumentoSVGAsync(grafico, idioma, TipoDocumento.PDF);

            //using (MemoryStream pdfStream = new MemoryStream())
            //{
            using (var svgStream = new MemoryStream())
            {



                svgDocument.Save(svgStream);
                Console.WriteLine(svgDocument.ToString());
                svgStream.Seek(0, SeekOrigin.Begin);
                var svgBytes = svgStream.ToArray();

                CreatePdfSample pdf = new CreatePdfSample();
                pdf.Init();
                pdf.Cargar(svgBytes, TipoDocumento.PDF);

                var svg = new SkiaSharp.Extended.Svg.SKSvg();
                //svg.Load(svgStream);
                using (var bitMap = new SKBitmap((int)svg.CanvasSize.Width, (int)svg.CanvasSize.Height))
                using (SKCanvas canvas = new SKCanvas(bitMap))
                {
                    pdf.DrawSample(canvas, Documento.ObtenerTamano().ancho, Documento.ObtenerTamano().alto);
                    byte[] pdfBytes = pdf.PDF.ToArray();

                    // Puedes devolver los bytes del PDF como respuesta HTTP
                    return File(pdfBytes, "application/pdf", "algoritmo.pdf");


                    //canvas.DrawPicture(svg.Picture);
                    //canvas.Flush();
                    //canvas.Save();

                    //using (SKImage image = SKImage.FromBitmap(bitMap))
                    //{
                    //    using (SKData data = image.Encode(SKEncodedImageFormat.Png, 80))
                    //    {
                    //        MemoryStream memStream = new MemoryStream();
                    //        data.SaveTo(memStream);
                    //        memStream.Seek(0, SeekOrigin.Begin);


                    //        ///this._flagImage = ImageSource.FromStream(() => memStream);
                    //    }
                    //}
                }

                return null;


                //    //Creating a License Manager object
                //    LicenseManager oLicenseManager = new LicenseManager();
                //    oLicenseManager.RegisterKEY("LICENSE_KEY");

                //    using GdPictureDocumentConverter gdpictureDocumentConverter = new GdPictureDocumentConverter();
                //    // Load the source document.
                //    gdpictureDocumentConverter.LoadFromStream(svgStream, GdPicture14.DocumentFormat.DocumentFormatSVG);
                //    // Save the output in a new PDF document.
                //    var svgStream2 = new MemoryStream();

                //    gdpictureDocumentConverter.SaveAsPDF(svgStream2);



                //    byte[] pdfBytes = svgStream2.ToArray();

                //    // Puedes devolver los bytes del PDF como respuesta HTTP
                //    return File(pdfBytes, "application/pdf", "archivo.pdf");


                //using var document = new SVGDocument("image.svg");
                //var options = new PdfSaveOptions();
                //Converter.ConvertSVG(document, options, "output.pdf");


                //svgStream.Seek(0, SeekOrigin.Begin);
                //var svgDoc = SvgDocument.Open<SvgDocument>(svgStream);
                //var width = 800; // Ancho deseado de la imagen
                //var height = 600; // Alto deseado de la imagen
                //var surface = SKSurface.Create(new SKImageInfo(width, height));
                //var canvas = surface.Canvas;




                //svgDoc.Draw(canvas);
                //using (var imgStream = new MemoryStream())
                //{
                //    using (var img = surface.Snapshot())
                //    {
                //        using (var imgData = img.Encode(SKEncodedImageFormat.Png, 100))
                //        {
                //            imgData.SaveTo(imgStream);
                //            imgStream.Seek(0, SeekOrigin.Begin);
                //        }
                //        imgStream.Seek(0, SeekOrigin.Begin);
                //        var pdf = new PdfDocument();
                //        var page = pdf.AddPage();
                //        var gfx = XGraphics.FromPdfPage(page);
                //        byte[] imgBytes = imgStream.ToArray();
                //        Stream stream = new MemoryStream(imgBytes);
                //        Func<Stream> funcionStream = () => stream;
                //        var xImg = XImage.FromStream(funcionStream);
                //        gfx.DrawImage(xImg, 0, 0);
                //        var contentType = "application/pdf";
                //        pdf.Save(pdfStream, false);
                //        pdfStream.Seek(0, SeekOrigin.Begin);
                //        var response = new FileContentResult(pdfStream.ToArray(), contentType)
                //        {
                //            FileDownloadName = "archivo.pdf"
                //        };

                //        return response;
                //    }
                //}


                //}
            }
        }

        private static void RemoveAllNamespaces(XElement element)
        {
            element.Name = element.Name.LocalName;

            foreach (var node in element.DescendantNodes())
            {
                var xElement = node as XElement;
                if (xElement != null)
                {
                    RemoveAllNamespaces(xElement);
                }
            }
        }

        private async Task<Stream> ObtenerSVGDesdeURL(string url)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    var response = await httpClient.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    using (var svgStream = new MemoryStream())
                    {
                        await response.Content.CopyToAsync(svgStream);
                        svgStream.Seek(0, SeekOrigin.Begin);
                        return svgStream;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar el archivo SVG desde la URL: {ex.Message}");
                throw;
            }
        }

        private async Task<XDocument> CrearDocumentoSVGAsync(string grafico, string idioma, TipoDocumento tipoDocumento)
        {
            switch (idioma)
            {
                case "es":
                    idioma = "spanish";
                    break;
                case "en":
                    idioma = "english";
                    break;
                case "pt":
                    idioma = "portuguese";
                    break;
            }
            Conexion conectar = new Conexion();
            List<Algoritmo> algoritmos = await conectar.CargarTodoAsync();

            List<Id> listaAlgoritmo = algoritmos[0].Ids;
            var algoritmoSeleccionado = listaAlgoritmo.Where(t=>t.graphics.diagramAll.StartsWith(grafico)).FirstOrDefault();  

            try
            {
                //string assemblyName = "OPS.Controladores";
                //string resourcePath = "Algoritmo1.svg";
                //Assembly assembly = Assembly.GetExecutingAssembly();

                using (var httpClient = new HttpClient())
                {
                    var response = await httpClient.GetAsync("https://ops.tactomotion.com/SVG/" + grafico);
                    response.EnsureSuccessStatusCode();
                    using (var svgStream = new MemoryStream())
                    {
                        if (svgStream.Position > 0)
                        {
                            svgStream.Position = 0;
                        }
                        await response.Content.CopyToAsync(svgStream);
                        svgStream.Seek(0, SeekOrigin.Begin); // Reinicia la posición del MemoryStream
                        if (svgStream != null)
                        {
                            XDocument svgDocument = XDocument.Load(svgStream);
                            if (svgStream.Position > 0)
                            {
                                svgStream.Position = 0;
                            }
                            XDocument xDoc = XDocument.Load(svgStream);

                            XNamespace svg = "http://www.w3.org/2000/svg";

                            var svgNamespace = svgDocument.Root.GetDefaultNamespace();

                            // Crea el elemento de texto
                            var watermarkText = new XElement(svgNamespace + "text",
                                new XAttribute("x", "95%"),
                                new XAttribute("y", "30"),
                                new XAttribute("text-anchor", "end"),
                                new XAttribute("font-size", "18"),
                                new XAttribute("fill", "rgba(255, 255, 255, 0.5)"),
                                "[Esta es la marca de agua]"
                            );

                            // Agrega el texto de la marca de agua al documento
                            svgDocument.Root.Add(watermarkText);


                            foreach (Statement editor in algoritmoSeleccionado.statements.ToList())
                            {
                                if(editor == null)
                                {
                                    continue;
                                }

                                #region "Referencias SVG"
                                PropertyInfo[] properties = typeof(Statement).GetProperties();
                                string propiedad = "";
                                dynamic referenceProperty = null;
                                foreach (var property in properties)
                                {
                                    if (property.PropertyType.Name.StartsWith("Reference"))
                                    {
                                        object value = property.GetValue(editor);
                                        if (value != null)
                                        {
                                            referenceProperty = property.GetValue(editor);
                                            propiedad = property.Name;
                                        }
                                    }
                                }

                                int posicion = algoritmoSeleccionado.statements.IndexOf(editor);
                                string idPersonalizado = $"statement{posicion}_{propiedad}text";
                                var textElements = svgDocument.Descendants(svg + "text").Where(e => e.Attribute("id")?.Value == idPersonalizado);

                                foreach (var textElement in textElements)
                                {
                                    double rectWidth = 220;
                                    Type referenceType = referenceProperty.GetType();
                                    PropertyInfo[] referenceProperties = referenceType.GetProperties();

                                    var resultado = "";
                                    foreach (var referenceProp in referenceProperties)
                                    {
                                        object value = referenceProp.GetValue(referenceProperty);
                                        Console.WriteLine($" - {referenceProp.Name}: {value}");
                                        if (referenceProp.Name.ToLower().Contains(idioma))
                                        {
                                            resultado = value.ToString();
                                        }
                                    }
                                    SetiarTexto(grafico, idioma, tipoDocumento, rectWidth, resultado, textElement, Tipo.CajaTexto);
                                }
                                #endregion

                                #region "Statments SVG"
                                posicion = algoritmoSeleccionado.statements.IndexOf(editor);
                                idPersonalizado = $"statementText{posicion}";
                                textElements = svgDocument.Descendants(svg + "text").Where(e => e.Attribute("id")?.Value == idPersonalizado);
                                var resultado1 = "";
                                switch (idioma)
                                {
                                    case "spanish":
                                        resultado1 = algoritmoSeleccionado.statements[int.Parse(posicion.ToString())].statementText.statementTextSpanish;
                                        break;
                                    case "english":
                                        resultado1 = algoritmoSeleccionado.statements[int.Parse(posicion.ToString())].statementText.statementTextEnglish;
                                        break;
                                    case "portuguese":
                                        resultado1 = algoritmoSeleccionado.statements[int.Parse(posicion.ToString())].statementText.statementTextPortuguese;
                                        break;
                                }
                                foreach (var textElement in textElements)
                                {
                                    double rectWidth = 170;
                                    SetiarTexto(grafico, idioma, tipoDocumento, rectWidth, resultado1, textElement, Tipo.CajaTextoCorta);
                                }
                                #endregion

                                #region "Title SVG"
                                idPersonalizado = $"title";
                                textElements = svgDocument.Descendants(svg + "text").Where(e => e.Attribute("id")?.Value == idPersonalizado);
                         
                                switch (idioma)
                                {
                                    case "spanish":
                                        resultado1 = algoritmoSeleccionado.title.titleSpanish;
                                        break;
                                    case "english":
                                        resultado1 = algoritmoSeleccionado.title.titleEnglish;
                                        break;
                                    case "portuguese":
                                        resultado1 = algoritmoSeleccionado.title.titlePortuguese;
                                        break;
                                }
                                foreach (var textElement in textElements)
                                {
                                    double rectWidth = 310;
                                    SetiarTexto(grafico, idioma, tipoDocumento, rectWidth, resultado1, textElement, Tipo.CajaTextoCorta);
                                }
                                #endregion

                                #region "Start SVG"
                                idPersonalizado = $"titleStart";
                                textElements = svgDocument.Descendants(svg + "text").Where(e => e.Attribute("id")?.Value == idPersonalizado);
                   
                                switch (idioma)
                                {
                                    case "spanish":
                                        resultado1 = "Inicio";
                                        break;
                                    case "english":
                                        resultado1 = "Start";
                                        break;
                                    case "portuguese":
                                        resultado1 = "Começar";
                                        break;
                                }
                                foreach (var textElement in textElements)
                                {
                                    textElement.Value = resultado1;
                                }
                                #endregion

                                #region "Si SVG"
                                idPersonalizado = $"titleSi";
                                textElements = svgDocument.Descendants(svg + "text").Where(e => e.Attribute("id")?.Value == idPersonalizado);
                            

                                switch (idioma)
                                {
                                    case "spanish":
                                        resultado1 = "SI";
                                        break;
                                    case "english":
                                        resultado1 = "YES";
                                        break;
                                    case "portuguese":
                                        resultado1 = "SIM";
                                        break;
                                }
                                foreach (var textElement in textElements)
                                {
                                    textElement.Value = resultado1;
                                }
                                #endregion

                                #region "No Sabe SVG"
                                idPersonalizado = $"titleNoSabe";
                                textElements = svgDocument.Descendants(svg + "text").Where(e => e.Attribute("id")?.Value == idPersonalizado);
                         
                                switch (idioma)
                                {
                                    case "spanish":
                                        resultado1 = "NO LO SE";
                                        break;
                                    case "english":
                                        resultado1 = "DON’T KNOW";
                                        break;
                                    case "portuguese":
                                        resultado1 = "NÃO SEI";
                                        break;
                                }
                                foreach (var textElement in textElements)
                                {
                                    textElement.Value = resultado1;
                                }
                                #endregion

                                //foreach (var textElement in textElements.ToList())
                                //{
                                //    string ok = textElement.Value;
                                //}
                            }
                            return svgDocument;
                        }
                        else
                        {
                            Console.WriteLine("El recurso SVG no se encontró.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar el recurso SVG: {ex.Message}");
            }

            return null;
        }

        private void SetiarTexto(string grafico, string idioma, TipoDocumento tipoDocumento, double rectWidth, string resultado, XElement textElement, Tipo tipo)
        {
          
            string userAgent = Request.Headers["User-Agent"].ToString();
            switch (tipoDocumento)
            {
                case TipoDocumento.SVG:


                    if (EsNavegadorDeEscritorio(userAgent))
                    {
                        if(tipo == Tipo.CajaTexto)
                        {
                            rectWidth = 1400;
                        }
                    }
                    else if (EsNavegadorMovil(userAgent))
                    {
                        if (tipo == Tipo.CajaTexto)
                        {
                            rectWidth = 1400;
                        }
                    }
                    else
                    {
                        rectWidth = 220;
                    }


                    break;
                case TipoDocumento.PDF:


                    if (EsNavegadorDeEscritorio(userAgent))
                    {
                        rectWidth = 200;
                    }
                    else if (EsNavegadorMovil(userAgent))
                    {
                        rectWidth = 190;
                    }
                    else
                    {
                        rectWidth = 200;
                    }


                    break;
            }

            resultado = resultado.Replace("<sup class=\"subCirculo\">", "|");
            resultado = resultado.Replace("</sup>", "|");

            string[] lines = SplitTextToFitRectangle(resultado, rectWidth - 10, 12);

            bool primer = false;
            foreach (string line in lines)
            {
                XElement tspan = new XElement("tspan");

                if (line.Contains("|"))
                {
                    string[] parts = line.Split(new[] { "|", }, StringSplitOptions.RemoveEmptyEntries);
                    tspan.Add(parts[0]);
                    XElement sup = new XElement("tspan", parts[1]);
                    sup.SetAttributeValue("dy", "-0.3em");
                    tspan.Add(sup);
                    if (parts.Length > 2)
                    {
                        tspan.Add(parts[2]);
                    }
                }
                else
                {
                    tspan.Add(line);
                }

                tspan.SetAttributeValue("x", "0");

                if (!primer)
                {
                    tspan.SetAttributeValue("dy", "0");
                    primer = true;
                }
                else
                {
                    tspan.SetAttributeValue("dy", "1.2em");
                }

                RemoveAllNamespaces(tspan);
                textElement.Add(tspan);

                foreach (var xmlnsAttribute in tspan.Attributes().Where(attr => attr.Name.Namespace == XNamespace.Xmlns))
                {
                    if (string.IsNullOrEmpty(xmlnsAttribute.Value))
                    {
                        xmlnsAttribute.Remove();
                    }
                }
            }

            //if (editor.tipo == Tipo.CajaTexto)
            //{

            //}
            //else
            //{
            //    textElement.Value = resultado;
            //}
        }


        private string[] SplitTextToFitRectangle(string text, double maxWidth, int fontSize)
        {
            var lines = new List<string>();
            var currentLine = new StringBuilder();
            var words = text.Split(' '); // Dividir el texto en palabras

            foreach (string word in words)
            {
                // Calcula el ancho actual de la línea incluyendo el espacio para la palabra
                double currentLineWidth = TextLength(currentLine.ToString(), fontSize) + TextLength(word + " ", fontSize);

                if (currentLineWidth <= maxWidth)
                {
                    // Agrega la palabra a la línea actual
                    if (currentLine.Length > 0)
                    {
                        currentLine.Append(' '); // Agrega un espacio si la línea no está vacía
                    }
                    currentLine.Append(word);
                }
                else
                {
                    // La palabra no cabe en la línea actual, así que agrega la línea actual a la lista de líneas
                    lines.Add(currentLine.ToString());
                    currentLine.Clear();
                    currentLine.Append(word); // Inicia una nueva línea con la palabra actual
                }
            }

            // Agrega la última línea si existe
            if (currentLine.Length > 0)
            {
                lines.Add(currentLine.ToString());
            }

            return lines.ToArray();
        }

        private double TextLength(string text, int fontSize)
        {
            return text.Length * fontSize * 0.54;
        }

        private bool EsNavegadorDeEscritorio(string userAgent)
        {
            return !string.IsNullOrWhiteSpace(userAgent) && userAgent.Contains("Windows NT");
        }

        private bool EsNavegadorMovil(string userAgent)
        {
            return !string.IsNullOrWhiteSpace(userAgent) && userAgent.Contains("Mobile");
        }
    }
}
