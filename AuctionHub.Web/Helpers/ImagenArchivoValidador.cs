using System;
using System.IO;
using System.Web;

namespace AuctionHub.Web.Helpers
{
    public static class ImagenArchivoValidador
    {
        public const int MaxTamanoBytes = 2 * 1024 * 1024; // 2 MB
        private const string CarpetaWebItems = "/Uploads/Items/";

        // Firmas mágicas de bytes (tipo real del archivo)
        private static readonly byte[] PngHeader = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        private static readonly byte[] PngIhdr = new byte[] { 0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52 };
        private static readonly byte[] JpgHeader = new byte[] { 0xFF, 0xD8, 0xFF };

        public static bool EsImagenValida(HttpPostedFileBase archivo, bool esObligatorio, out string mensajeError)
        {
            string extensionReal;
            return EsImagenValida(archivo, esObligatorio, out extensionReal, out mensajeError);
        }

        public static bool EsImagenValida(HttpPostedFileBase archivo, bool esObligatorio, out string extensionReal, out string mensajeError)
        {
            extensionReal = null;
            mensajeError = null;

            bool sinArchivo = archivo == null || (archivo.ContentLength == 0 && string.IsNullOrWhiteSpace(archivo.FileName));
            if (sinArchivo)
            {
                if (esObligatorio)
                {
                    mensajeError = "Debe adjuntar una imagen en formato JPG o PNG.";
                    return false;
                }

                return true;
            }

            if (archivo.ContentLength <= 0)
            {
                mensajeError = "El archivo seleccionado está vacío o es inválido.";
                return false;
            }

            if (archivo.ContentLength > MaxTamanoBytes)
            {
                mensajeError = "La imagen no puede superar los 2 MB de tamaño.";
                return false;
            }

            if (archivo.InputStream == null || !archivo.InputStream.CanRead)
            {
                mensajeError = "No se pudo leer el archivo adjuntado.";
                return false;
            }

            try
            {
                if (archivo.InputStream.CanSeek)
                {
                    archivo.InputStream.Position = 0;
                }

                byte[] encabezado = new byte[24];
                int bytesLeidos = LeerExacto(archivo.InputStream, encabezado, encabezado.Length);

                if (bytesLeidos < 16)
                {
                    mensajeError = "El archivo es inválido o está corrupto.";
                    return false;
                }

                if (EsPngReal(encabezado, bytesLeidos))
                {
                    extensionReal = ".png";
                    return true;
                }

                if (EsJpgReal(encabezado, bytesLeidos, archivo.InputStream))
                {
                    extensionReal = ".jpg";
                    return true;
                }

                mensajeError = "El archivo adjuntado no corresponde a una imagen real en formato JPG o PNG.";
                return false;
            }
            catch (IOException)
            {
                mensajeError = "No se pudo validar el archivo adjuntado.";
                return false;
            }
            finally
            {
                if (archivo.InputStream.CanSeek)
                {
                    archivo.InputStream.Position = 0;
                }
            }
        }

        public static string GuardarImagen(HttpPostedFileBase archivo, string extensionReal, HttpServerUtilityBase server)
        {
            if (archivo == null || string.IsNullOrWhiteSpace(extensionReal) || server == null)
            {
                return null;
            }

            string carpetaFisica = server.MapPath("~" + CarpetaWebItems);
            if (!Directory.Exists(carpetaFisica))
            {
                Directory.CreateDirectory(carpetaFisica);
            }

            string nombreArchivo = Guid.NewGuid().ToString("N") + extensionReal;
            string rutaFisica = Path.Combine(carpetaFisica, nombreArchivo);

            if (archivo.InputStream.CanSeek)
            {
                archivo.InputStream.Position = 0;
            }

            archivo.SaveAs(rutaFisica);

            return CarpetaWebItems + nombreArchivo;
        }

        public static void EliminarImagenSiExiste(string rutaRelativa, HttpServerUtilityBase server)
        {
            if (string.IsNullOrWhiteSpace(rutaRelativa) || server == null)
            {
                return;
            }

            if (!rutaRelativa.StartsWith(CarpetaWebItems, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            try
            {
                string rutaFisica = server.MapPath("~" + rutaRelativa);
                if (File.Exists(rutaFisica))
                {
                    File.Delete(rutaFisica);
                }
            }
            catch (IOException)
            {
                // Ignorar error de eliminación de archivo anterior para no interrumpir la operación guardada
            }
            catch (UnauthorizedAccessException)
            {
                // Ignorar error de permisos al limpiar archivo anterior
            }
        }

        private static int LeerExacto(Stream stream, byte[] buffer, int cantidad)
        {
            int total = 0;
            while (total < cantidad)
            {
                int leidos = stream.Read(buffer, total, cantidad - total);
                if (leidos == 0)
                {
                    break;
                }
                total += leidos;
            }
            return total;
        }

        private static bool EsPngReal(byte[] encabezado, int bytesLeidos)
        {
            if (bytesLeidos < 24)
            {
                return false;
            }

            // Firma PNG (8 bytes)
            for (int i = 0; i < PngHeader.Length; i++)
            {
                if (encabezado[i] != PngHeader[i])
                {
                    return false;
                }
            }

            // Chunk obligatorio IHDR (longitud 13 + "IHDR")
            for (int i = 0; i < PngIhdr.Length; i++)
            {
                if (encabezado[8 + i] != PngIhdr[i])
                {
                    return false;
                }
            }

            // Ancho y alto deben ser mayores a 0 (big-endian)
            uint ancho = ((uint)encabezado[16] << 24) | ((uint)encabezado[17] << 16) | ((uint)encabezado[18] << 8) | encabezado[19];
            uint alto = ((uint)encabezado[20] << 24) | ((uint)encabezado[21] << 16) | ((uint)encabezado[22] << 8) | encabezado[23];

            return ancho > 0 && alto > 0;
        }

        private static bool EsJpgReal(byte[] encabezado, int bytesLeidos, Stream stream)
        {
            if (bytesLeidos < 16)
            {
                return false;
            }

            // Firma SOI + marcador inicial JPEG (FF D8 FF)
            if (encabezado[0] != JpgHeader[0] ||
                encabezado[1] != JpgHeader[1] ||
                encabezado[2] != JpgHeader[2])
            {
                return false;
            }

            // Cuarto byte debe ser un marcador JPEG válido (APP0-APP15, DQT, SOF, DHT, COM, DRI)
            byte marcador = encabezado[3];
            bool marcadorValido = (marcador >= 0xE0 && marcador <= 0xEF) ||
                                  (marcador >= 0xC0 && marcador <= 0xC4) ||
                                  marcador == 0xDB ||
                                  marcador == 0xDD ||
                                  marcador == 0xFE;

            if (!marcadorValido)
            {
                return false;
            }

            // Verificar marcador de fin de imagen JPEG (EOI: FF D9) en el tramo final del archivo
            if (stream.CanSeek && stream.Length >= 2)
            {
                int ventana = (int)Math.Min(64, stream.Length);
                stream.Position = stream.Length - ventana;
                byte[] cola = new byte[ventana];
                int leidosCola = LeerExacto(stream, cola, ventana);

                bool tieneEoi = false;
                for (int i = leidosCola - 2; i >= 0; i--)
                {
                    if (cola[i] == 0xFF && cola[i + 1] == 0xD9)
                    {
                        tieneEoi = true;
                        break;
                    }
                }

                if (!tieneEoi)
                {
                    return false;
                }
            }

            return true;
        }
    }
}