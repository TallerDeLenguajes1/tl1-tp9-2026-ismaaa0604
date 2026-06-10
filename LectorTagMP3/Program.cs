using System.IO;
bool bandera = false;
do{
    Console.WriteLine("Ingrese la ruta del archivo");
    string ? ruta = Console.ReadLine();
    if(File.Exists(ruta)){
        bandera = true;
        Id3v1Tag miCancion = new Id3v1Tag();
        miCancion.leerArchivo(ruta);
        Console.WriteLine("----------Informacion de la cancion---------");
        Console.WriteLine($"El titulo de la cancion es: {miCancion.Titulo}");
        Console.WriteLine($"El Artista de la cancion es: {miCancion.Artista}");
        Console.WriteLine($"El Album de la cancion se llama: {miCancion.Album}");
        Console.WriteLine($"El Año de la cancion es: {miCancion.Año}");
    }
    else
    {
        Console.WriteLine("No se encuentra el archivo en la ruta ingresada");
    }
}while(bandera == false);