namespace BmiCalculator.Models
{
    public class BmiViewModel
    {
        public BmiInputModel Input { get; set; } = new BmiInputModel();
        public BmiResultModel? Result { get; set; }
        public bool HasResult => Result != null;
    }
}
