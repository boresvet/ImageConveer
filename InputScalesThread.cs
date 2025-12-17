using Npgsql;

namespace ImageConvert
{
    public class InputScalesThread
    {
        private CircularBuffer<ScaleClass> scalesQueue = new CircularBuffer<ScaleClass>();
        private NpgsqlConnection dbConnection;

        public InputScalesThread(string connString, CircularBuffer<ScaleClass> scalesQueue)
        {
            ///string connString = "Host=localhost;Username=myuser;Password=mypass;Database=mydatabase";
            dbConnection = new NpgsqlConnection(connString);
            this.scalesQueue = scalesQueue;
        }

        public void Enqueue(ScaleClass input)
        {
            scalesQueue.Enqueue(input);
        }
        public ScaleClass Dequeue()
        {
            return scalesQueue.Dequeue();
        }

        public void Start()
        {
            dbConnection.Open();

            ///var command = new NpgsqlCommand();
            while (true)
            {
                using (NpgsqlCommand command = new NpgsqlCommand("SELECT (ID, Time, Speed, Height, LaneNumber) FROM Scales WHERE Image IS NULL", dbConnection))
                {
                    using NpgsqlDataReader dataReader = command.ExecuteReader();
                    while (dataReader.Read())
                    {
                        using var internalReader = dataReader.GetData(0);//row reader
                        while(internalReader.Read())
                        {
                            scalesQueue.Enqueue(new ScaleClass
                            {
                                ID = internalReader.GetFieldValue<Int32>(0),
                                Time = internalReader.GetFieldValue<DateTime>(1),
                                Speed = internalReader.GetFieldValue<Double>(2),
                                Height = internalReader.GetFieldValue<Int32>(3),
                                LaneNumber = internalReader.GetFieldValue<Int32>(4)
                            });
                        }
                    }
                    dataReader.Close();
                }
            }
        }
    }
}