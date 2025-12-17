namespace ImageConvert
{
    public class ScaleClass
    {
        public DateTime Time { get; set; }
        public Int32 Length { get; set; }
        public double Speed { get; set; }
        public Int32 Height { get; set; }
        public Int32 LaneNumber { get; set; }
        public Int32 ID { get; internal set; }

        public bool Item1rItem2(ScaleClass input)
        {
            return (ID == input.ID);
        }
    }
}