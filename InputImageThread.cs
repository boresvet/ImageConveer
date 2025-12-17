using Npgsql;

namespace ImageConvert
{
    public class InputImageThread
    {
        private CircularBuffer<ImageClass> imageQueue = new CircularBuffer<ImageClass>();
        private NpgsqlConnection dbConnection;

        public InputImageThread(string connString, CircularBuffer<ImageClass> imageQueue)
        {
            ///string connString = "Host=localhost;Username=myuser;Password=mypass;Database=mydatabase";
            this.dbConnection = new NpgsqlConnection(connString);
            this.imageQueue = imageQueue;
            dbConnection.Open();
        }


        /*public void DeleteImages(int laneNumber)
        {
            lock (imageQueue.lockObj)
                imageQueue.Enqueue(new Image
                {
                    Time = 0,
                    ImageName = "",
                    Speed = 0,
                    LaneNumber = -1
                });

            while (imageQueue.Dequeue().LaneNumber != laneNumber) ;
            var image = imageQueue.Dequeue();
            image.LaneNumber = -1;
        }*/

        public void Start()
        {
            dbConnection.Open();

            ///var command = new NpgsqlCommand();
            while (true)
            {
                using (NpgsqlCommand command = new NpgsqlCommand("SELECT * FROM pic.Images", dbConnection))
                {
                    using NpgsqlDataReader dataReader = command.ExecuteReader();
                    while (dataReader.Read())
                    {
                        using var internalReader = dataReader.GetData(0);//row reader
                        while(internalReader.Read())
                        {
                            imageQueue.Enqueue(new ImageClass
                            {
                                ID = internalReader.GetFieldValue<Int32>(0),
                                Time = internalReader.GetFieldValue<DateTime>(0),
                                Speed = internalReader.GetFieldValue<Double>(1),
                                image = internalReader.GetFieldValue<byte[]>(2),
                                LaneNumber = internalReader.GetFieldValue<Int32>(3)
                            });
                        }
                    }
                    dataReader.Close();
                }
            }
        }
    }
}