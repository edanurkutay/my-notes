using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices.JavaScript;
using WebApplication1.Models;
using WebApplication1.Models.ViewModels;


namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        #region ViewResult
        //public ViewResult GetProducts()
        //{
        //    // Kullanıcıya view render edip gösterilecekse ViewResult kullanılır.
        //    ViewResult result = new ViewResult();
        //    return result;
        //}
        #endregion
        #region PartialViewResult
        //public PartialViewResult GetProducts()
        //{
        //    //ViewResult genel sayfayı render ederken, PartialViewResult sayfanın bir bölümünü render etmek için kullanılır.

        //    PartialViewResult result = PartialView();
        //    return result;
        //}
        #endregion
        #region JsonResult

        //public JsonResult GetProducts()
        //{
        //    //JsonResult, verileri JSON formatında döndürmek için kullanılır. API'lerde ve AJAX çağrılarında yaygın olarak kullanılır.
        //    JsonResult result = Json(new Product
        //    {
        //        Id = 1,
        //        ProductName = "Kalem",
        //        Quantity = 100
        //    });
        //    return result;
        //}


        #endregion
        #region EmptyResult
        //public EmptyResult GetProducts()
        //{
        //    //EmptyResult, hiçbir içerik döndürmeyen bir sonucu temsil eder. Genellikle, bir işlem başarılı olduğunda ancak kullanıcıya herhangi bir veri döndürülmediğinde kullanılır.
        //    return new EmptyResult();
        //}
        ////ya da şöyle de yazılabilir
        //public void GetProducts()
        //{

        //}
        #endregion
        #region ContentResult
        //public ContentResult GetProducts()
        //{
        //    //ContentResult, düz metin, HTML veya diğer içerik türlerini döndürmek için kullanılır. Genellikle basit metin yanıtları için kullanılır.
        //    ContentResult result = Content("asıl ben rica ederim dedim ya. Ben o zamanlar rica ederimin anlamını bilmiyorum");
        //    return result;
        //}

        #endregion
        //JsonResult ve ContentResult genellikle Ajax isteklerinde kullanılır. Formatı bozmamak için.
        #region ActionResult
        //public ActionResult GetProducts()
        //{
        //    //ActionResult, tüm ActionResult türlerinin temel sınıfıdır. Bu, bir eylem yönteminin farklı türlerde sonuçlar döndürebilmesini sağlar.
        //    return View();
        //}
        #endregion
        #region NonAction NonController

        ////[NonController] //Bu attribute ile işaretlenen sınıflar controller olarak kabul edilmezler. Yani bu sınıfların action metotlarına HTTP istekleri ile erişilemez.

        //public IActionResult GetProducts()
        //{
        //    X();
        //    return View();
        //}

        //[NonAction] //Bu attribute ile işaretlenen metotlar action olarak kabul edilmezler. Yani bu metotlara HTTP istekleri ile erişilemez.
        //public void X()
        //{

        //}
        #endregion

        public IActionResult Index()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, ProductName = "Kalem", Quantity = 100 },
                new Product { Id = 2, ProductName = "Defter", Quantity = 200 },
                new Product { Id = 3, ProductName = "Silgi", Quantity = 300 }
            };

            ////Contorller'dan View'e veri taşımak için 4 yöntem vardır.
            #region 1. Model bazlı veri taşıma
            //return View (products);
            #endregion

            #region Veri Taşıma Kontrolleri 3 tanedir
            //3 tane veri taşıma kontrolü vardır.
            #region 1. ViewBag
            ////ViewBag dinamik bir yapıdır.Dinamik bir değişkenle taşıma işlemi yapar. Çalışma zamanında özellikler eklenebilir veya kaldırılabilir. Runtime da türü belirlenir.
            //ViewBag.products = products;
            #endregion

            #region 2. ViewData
            ////ViewData, ViewBag'e benzer ancak sözlük (dictionary) tabanlı bir yapıdır. Anahtar-değer çiftleri kullanarak veri taşır. Tür dönüşümü gerekebilir.
            //ViewData["products"] = products; //boxing yapıyo 
            #endregion

            #region 3. TempData
            ////TempData, bir istekten diğerine veri taşımak için kullanılır. Genellikle yönlendirme (redirect) işlemlerinde kullanılır. Veriler, bir sonraki istekten sonra silinir. cookie veya session tabanlı olabilir.
            //TempData["products"] = products; //boxing yapıyo
            #endregion
            #endregion


            TempData["x"] = 5;
            ViewBag.x = 5;
            ViewData["x"] = 5;

            return RedirectToAction("Index2");
        }

        public IActionResult Index2()
        {
            var v1 = ViewBag.x;
            var v2 = ViewData["x"];
            var v3 = TempData["x"];
            return View();
        }

        public IActionResult GetProducts()
        {
            Product product = new Product
            {
                Id = 4,
                ProductName = "Kitap",
                Quantity = 400
            };

            User user = new User
            {
                Id = 1,
                Name = "Ali",
                LastName = "Yılmaz"
            };

            #region ViewModel model bazlı veri taşıma

            //UserProduct userProduct = new UserProduct
            //{
            //    User = user,
            //    Product = product,
            //};
            //return View(userProduct);

            #endregion


            #region Tuple model bazlı veri taşıma

            var userProduct = (product, user);

            return View(userProduct);
            #endregion


        }
    }
}
 