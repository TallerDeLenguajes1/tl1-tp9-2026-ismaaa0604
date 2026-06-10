using System.IO;
using System.Text;
public class Id3v1Tag
{
    public string ? Header {get; set;}
    public string ?Titulo {get; set;}
    public string ?Artista {get; set;}
    public string ?Album {get; set;}
    public string ?Año {get; set;}
    public string ?Comentario{get; set;}
    public string ?Genero {get; set;}
    public void leerArchivo(string ruta)
    {
        Encoding latin1 = Encoding.GetEncoding("latin1");
        using(FileStream archivo = new FileStream(ruta,FileMode.Open, FileAccess.Read)){
            archivo.Seek(-128,SeekOrigin.End);
            using(BinaryReader lector = new BinaryReader(archivo))
            {
                this.Header = latin1.GetString(lector.ReadBytes(3)).Trim('\0',' ');
                this.Titulo = latin1.GetString(lector.ReadBytes(30)).Trim('\0',' ');
                this.Artista = latin1.GetString(lector.ReadBytes(30)).Trim('\0', ' ');
                this.Album = latin1.GetString(lector.ReadBytes(30)).Trim('\0', ' ');
                this.Año = latin1.GetString(lector.ReadBytes(4)).Trim('\0', ' ');
                this.Comentario = latin1.GetString(lector.ReadBytes(30)).Trim('\0', ' ');
                
                this.Genero = lector.ReadByte().ToString();
            }
        }
    }
}