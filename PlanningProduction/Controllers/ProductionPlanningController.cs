using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PlanningProduction.Data;
using PlanningProduction.Models;

namespace PlanningProduction.Controllers
{
    public class ProductionPlanningController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductionPlanningController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<ProductionPlan> listData = _context.ProductionPlans
                .OrderByDescending(x => x.CreatedDate)
                .ToList();

            return View(listData);
        }

        [HttpPost]
        public IActionResult CreatePlan(ProductionPlan model)
        {
            BalancingPlan(model);

            _context.ProductionPlans.Add(model);
            model.CreatedDate = DateTime.Now;
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        #region Helper
        private void BalancingPlan(ProductionPlan model)
        {
            {
                int[] dataOriginal = new int[7];
                dataOriginal[0] = model.SeninOriginal;
                dataOriginal[1] = model.SelasaOriginal;
                dataOriginal[2] = model.RabuOriginal;
                dataOriginal[3] = model.KamisOriginal;
                dataOriginal[4] = model.JumatOriginal;
                dataOriginal[5] = model.SabtuOriginal;
                dataOriginal[6] = model.MingguOriginal;

                // hitung total produksi dan jumlah hari kerja
                int totalProduction = 0;
                int totalWorkingDays = 0;

                for (int i = 0; i < dataOriginal.Length; i++)
                {
                    if (dataOriginal[i] > 0)
                    {
                        totalProduction = totalProduction + dataOriginal[i];
                        totalWorkingDays++;
                    }
                }

                // jika tidak ada hari kerja, set semua hasil perencanaan ke 0
                if (totalWorkingDays == 0)
                {
                    model.SeninPlanned = 0;
                    model.SelasaPlanned = 0;
                    model.RabuPlanned = 0;
                    model.KamisPlanned = 0;
                    model.JumatPlanned = 0;
                    model.SabtuPlanned = 0;
                    model.MingguPlanned = 0;

                    return;
                }

                // tentukan rata-rata produksi per hari kerja, dan sisanya (remain)
                int averageProduction = totalProduction / totalWorkingDays;
                int remainProduction = totalProduction % totalWorkingDays;

                int[] averageResult = new int[7];

                // set nilai produksi rata-rata untuk hari kerja, dan 0 untuk hari tanpa produksi
                for (int i = 0; i < dataOriginal.Length; i++)
                {
                    if (dataOriginal[i] > 0)
                    {
                        averageResult[i] = averageProduction;
                    }
                    else
                    {
                        averageResult[i] = 0;
                    }
                }

                // distribusikan sisa (remain) ke hari kerja mulai dari produksi original tertinggi
                if (remainProduction > 0)
                {
                    // melacak jumlah sisa yang sudah ditambahkan
                    int remainAlreadyAdded = 0;

                    // whileloop sampai semua sisa terdistribusi
                    while (remainAlreadyAdded < remainProduction)
                    {
                        int biggestValue = 0;
                        int biggestIndex = -1;

                        // cari hari dengan nilai produksi original tertinggi yang belum melebihi rata-rata
                        for (int i = 0; i < averageResult.Length; i++)
                        {
                            if (dataOriginal[i] > biggestValue && averageResult[i] <= averageProduction)
                            {
                                biggestValue = dataOriginal[i];
                                biggestIndex = i;
                            }
                        }

                        // increment produksi pada hari yang dipilih dan update counter
                        if (biggestIndex >= 0)
                        {
                            averageResult[biggestIndex]++;
                            remainAlreadyAdded++;
                        }
                        else
                        {
                            break;
                        }
                    }
                }

                model.SeninPlanned = averageResult[0];
                model.SelasaPlanned = averageResult[1];
                model.RabuPlanned = averageResult[2];
                model.KamisPlanned = averageResult[3];
                model.JumatPlanned = averageResult[4];
                model.SabtuPlanned = averageResult[5];
                model.MingguPlanned = averageResult[6];
            }
        }


        #endregion
    }
}
