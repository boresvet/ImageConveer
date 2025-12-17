using Npgsql;

namespace ImageConvert
{
    public class SendResultTread
    {
        private CircularBuffer<ResultClass> scalesQueue = new CircularBuffer<ResultClass>();
        private NpgsqlConnection dbConnection;

        public SendResultTread(string connString, CircularBuffer<ResultClass> scalesQueue)
        {
            ///string connString = "Host=localhost;Username=myuser;Password=mypass;Database=mydatabase";
            dbConnection = new NpgsqlConnection(connString);
            this.scalesQueue = scalesQueue;
        }

        public void Enqueue(ResultClass input)
        {
            scalesQueue.Enqueue(input);
        }
        public ResultClass Dequeue()
        {
            return scalesQueue.Dequeue();
        }

        public void Start()
        {
            dbConnection.Open();

            ///var command = new NpgsqlCommand();
            while (true)
            {
                while (scalesQueue.IsNotEmpty())
                {


                        //using var internalReader = dataReader.GetData(0);//row reader
                        while(scalesQueue.IsNotEmpty())
                        {
                            var internalSender = scalesQueue.Dequeue();//row reader
                            var command = new NpgsqlCommand("UPDATE Scales SET image = @imageData WHERE id = @id", dbConnection);


                            using NpgsqlDataReader dataReader = command.ExecuteReader();
                            command.Parameters.AddWithValue("@image", internalSender.image);
                            command.Parameters.AddWithValue("@id", internalSender.ID);
                            command.ExecuteNonQuery();

                        }
                }
            }
            dbConnection.Close();
        }
    }
}