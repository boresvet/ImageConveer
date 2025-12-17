///using System;
using Npgsql;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ImageConvert
{

    class Program
    {
        public static void Main()
        {


            var ScalesDBConnectionString = "Host=localhost;Username=myuser;Password=mypass;Database=mydatabase";
            var ScalesQueue = new CircularBuffer<ScaleClass>();
            var scalesThread = new InputScalesThread(ScalesDBConnectionString, ScalesQueue);
            
            var ImageDBConnectionString = "Host=localhost;Username=myuser;Password=mypass;Database=mydatabase";
            var imageQueue = new CircularBuffer<ImageClass>();
            var imageThread = new InputImageThread(ImageDBConnectionString, imageQueue);

            var SendDBConnectionString = "Host=localhost;Username=myuser;Password=mypass;Database=mydatabase";
            var resultQueue = new CircularBuffer<ResultClass>();
            var resultThread = new SendResultTread(ImageDBConnectionString, resultQueue);


            var searchConverter = new SearchConverter(ScalesQueue, imageQueue, resultQueue);

            Task.Run(() => scalesThread.Start());
            Task.Run(() => imageThread.Start());
            Task.Run(() => searchConverter.Start());
            Task.Run(() => resultThread.Start());

            //searchConverter.Start();

            Console.ReadLine();
            ///Console.WriteLine("123");
        }
    }
}