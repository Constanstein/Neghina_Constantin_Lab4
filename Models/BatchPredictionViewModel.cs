using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using Neghina_Constantin_Lab4.Models;
using Neghina_Constantin_Lab4; 
using System.IO;
using System;
using System.Linq;

namespace Neghina_Constantin_Lab4.Models
{
    public class BatchPredictionViewModel
    {
        public IFormFile? File { get; set; }

        public List<PricePredictionModel.ModelOutput>? Predictions { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
