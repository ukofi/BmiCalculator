# BMI Calculator — ASP.NET Core MVC

A Body Mass Index (BMI) Calculator built as a full ASP.NET Core MVC web application. This project converts an original vanilla HTML/CSS/JavaScript implementation into a proper server-side MVC architecture using C#, Razor Views, model validation, and the MVC pattern.

## Features

- Server-side BMI calculation using a C# model
- Full MVC architecture: Controller, Models, and Razor Views
- Data Annotations validation with error messages
- Colour-coded weight condition labels (Underweight, Normal, Overweight, Obese)
- BMI reference table with the user's result row highlighted automatically
- Anti-forgery token protection on the form
- Clean responsive UI matching the original design
- No JavaScript required — fully server-side rendered

## BMI Categories

| BMI Range | Weight Condition |
|---|---|
| Below 18.5 | Underweight |
| 18.5 – 24.9 | Normal weight |
| 25.0 – 29.9 | Overweight |
| 30.0 and above | Obese |

## Project Structure

```
BmiCalculator/
├── Controllers/
│   └── BmiController.cs          # Handles GET and POST requests
├── Models/
│   ├── BmiInputModel.cs          # Form input with Data Annotations validation
│   ├── BmiResultModel.cs         # Calculation logic and result data
│   └── BmiViewModel.cs           # Combines input and result for the View
├── Views/
│   ├── Bmi/
│   │   └── Index.cshtml          # Main Razor View with form and result
│   ├── Shared/
│   │   └── _Layout.cshtml        # Shared HTML layout
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
├── wwwroot/
│   └── css/
│       └── site.css              # Application styles
├── Properties/
│   └── launchSettings.json
├── Program.cs                    # App entry point and middleware pipeline
├── appsettings.json
└── BmiCalculator.csproj
```

## MVC Pattern Explained

| Layer | File | Responsibility |
|---|---|---|
| Model | BmiInputModel.cs | Holds form data and validation rules |
| Model | BmiResultModel.cs | Contains the BMI calculation logic |
| Model | BmiViewModel.cs | Passes both input and result to the View |
| Controller | BmiController.cs | Handles HTTP GET and POST, calls model, returns View |
| View | Index.cshtml | Renders the form and result using Razor syntax |

## How to Run

### Requirements
- .NET 10 SDK — download from [dotnet.microsoft.com](https://dotnet.microsoft.com/download)
- Visual Studio 2022 or VS Code with C# extension

### Steps

```bash
# Clone the repository
git clone https://github.com/ukofi/bmi-calculator-mvc.git
cd bmi-calculator-mvc

# Run the application
dotnet run

# Open in browser
http://localhost:5000
```

## Key Concepts Demonstrated

- **ASP.NET Core MVC** architecture with separate Models, Views, and Controllers
- **Data Annotations** for server-side validation (`[Required]`, `[Range]`)
- **Tag Helpers** (`asp-for`, `asp-validation-for`, `asp-controller`, `asp-action`)
- **Razor syntax** for conditional rendering and model binding
- **Anti-forgery tokens** for form security
- **Static files middleware** for serving CSS from `wwwroot`
- **C# model logic** replacing JavaScript calculation

## Technologies Used

- ASP.NET Core MVC (.NET 10)
- C#
- Razor Views
- HTML5 and CSS3

## Author

**Unathi Kofi** — [github.com/ukofi](https://github.com/ukofi)
