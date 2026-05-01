namespace BmiCalculator.Models
{
    public class BmiResultModel
    {
        public double Weight { get; set; }
        public double Height { get; set; }
        public double BmiScore { get; set; }
        public string WeightCondition { get; set; } = string.Empty;
        public string ConditionClass { get; set; } = string.Empty;

        public static BmiResultModel Calculate(double weightKg, double heightCm)
        {
            double heightM = heightCm / 100.0;
            double bmi = weightKg / (heightM * heightM);

            string condition;
            string cssClass;

            if (bmi < 18.5)
            {
                condition = "Underweight";
                cssClass = "underweight";
            }
            else if (bmi < 25.0)
            {
                condition = "Normal weight";
                cssClass = "normal";
            }
            else if (bmi < 30.0)
            {
                condition = "Overweight";
                cssClass = "overweight";
            }
            else
            {
                condition = "Obese";
                cssClass = "obese";
            }

            return new BmiResultModel
            {
                Weight = weightKg,
                Height = heightCm,
                BmiScore = Math.Round(bmi, 2),
                WeightCondition = condition,
                ConditionClass = cssClass
            };
        }
    }
}
