using System.IO;
//using System.IO.FileInfo;
bool bandera  = false;

do{
    /*Console.WriteLine("Ingrese el path del directorio que quiere analizar");
    string ?ruta = Console.ReadLine();*/
    string ruta = @"C:\tp8-IsaIsmael\tl1-tp8-2026-ismaaa0604\ToDo";
    if (Directory.Exists(ruta))
    {
        Console.WriteLine("La ruta si existe");
        bandera = true;
        string[] directorios = Directory.GetDirectories(ruta);
        foreach(var directorio in directorios){
            string[] nuevoArreglo = directorio.Split("\\");
           //Console.WriteLine($" {nuevoArreglo[nuevoArreglo.Length - 1]}");
           Console.WriteLine($"Carpeta: {Path.GetFileName(directorio)}");
        }
        string[] archivos = Directory.GetFiles(ruta);
        List<Archivos> listaArchivos = new List<Archivos>();
        foreach(var archivo in archivos){
            FileInfo infoArchivo = new FileInfo(archivo); // trae toda la informacion del archivo
            double tamanio = Math.Round((double)infoArchivo.Length / 1024 , 2); //tamaño
            //string[] nuevoArregloA = archivo.Split("\\");
            DateTime ultimamodif = infoArchivo.LastWriteTime; //fecha
            Archivos archivos1 = new Archivos(infoArchivo.Name,tamanio,ultimamodif); //constructor
            //Console.WriteLine(archivos1.ToString());
            //Console.WriteLine($" Nombre del archivo: {nuevoArregloA[nuevoArregloA.Length - 1]} - Tamaño: {tamanio} KB");
            listaArchivos.Add(archivos1); // agregas el archivo
        }

        foreach(Archivos archiv in listaArchivos) // se recorre la lista
        {
            Console.Write(archiv.ToString());
        }
        List<string> lineasCsv = new List<string>() {"Nombre; Tamaño (KB) ; Fecha de modificacion"}; 
        foreach(Archivos archiv in listaArchivos) // se recorre la lista
        {
            string linea = $"{archiv.Nombre};{archiv.Tamaño:F2} ;{archiv.FechaModificacion:yyyy-mm-dd HH:mm:ss}";
            lineasCsv.Add(linea);
        }
        string rutaSalida = Path.Combine(ruta, "reporte_archivos.csv");
        File.WriteAllLines(rutaSalida,lineasCsv, System.Text.Encoding.UTF8);
    }
    else
    {
        Console.WriteLine("La ruta no existe");
    }
}while(bandera == false);