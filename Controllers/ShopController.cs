using DeckMaster.Data;
using DeckMaster.Models;
using DeckMaster.Repositories;
using DeckMaster.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace PayPalDemo.Controllers
{
  
    public class ShopController : Controller
    {
        private readonly ProductRepo _productRepo;
        private ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        

        // Constructor receives the context through dependency injection.
        public ShopController(ApplicationDbContext context,
            ProductRepo productRepo,
            UserManager<IdentityUser> userManager
           
            )
        {
            _productRepo = productRepo;
            _context = context;
            _userManager =userManager;
        }

        public IActionResult Index()
        {
            IEnumerable<ProductVM> products = _productRepo.GetAllProducts();

            return View("Index", products);
        }
        
        [Authorize]
        public async  Task<IActionResult> PayPalConfirmation(TransactionVM model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var userName = _userManager.GetUserName(User);
            var email = _userManager;
            var transaction = new Transaction
            {
                TransactionId = model.TransactionId,
                Amount = model.Amount,
                PayerName = model.PayerName,
                Email = _userManager.GetUserName(User), 
                MOP = "PayPal"
                
            };

            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
            return View("PayPalConfirmation",model);

        }
    }
}
