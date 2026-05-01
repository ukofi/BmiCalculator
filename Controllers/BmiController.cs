using BmiCalculator.Models;
using Microsoft.AspNetCore.Mvc;

namespace BmiCalculator.Controllers
{
    public class BmiController : Controller
    {
        // GET: /Bmi/Index
        [HttpGet]
        public IActionResult Index()
        {
            var viewModel = new BmiViewModel();
            return View(viewModel);
        }

        // POST: /Bmi/Index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(BmiViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            viewModel.Result = BmiResultModel.Calculate(
                viewModel.Input.Weight!.Value,
                viewModel.Input.Height!.Value
            );

            return View(viewModel);
        }
    }
}
