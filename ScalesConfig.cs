namespace ImageConvert
{
    public class ScalesConfig
    {
        public static ScalesConfig Instance;
        public double Length { get; set; }
        public double Speed { get; set; }
        public TimeSpan Inaccuracy { get; set; }
    }
}