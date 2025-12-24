using DeckMaster.Data;
using DeckMaster.Migrations;
using DeckMaster.Models;
using DeckMaster.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;

namespace DeckMaster.Controllers;
[Authorize (Roles = "Manager")]
public class TransactionController : Controller
{
    private ApplicationDbContext _context;
    private TransactionRepo _transactionRepo;

    public TransactionController(ApplicationDbContext context
    ,TransactionRepo transactionRepo
    )
    {
        _context = context;
        _transactionRepo = transactionRepo;
    }
    // GET
    public async Task<IActionResult> Index(string sortOrder,string searchString,int?pageNumber)
    {
        ViewData["CurrentSort"] = sortOrder;
        ViewBag.DateSortParm = (string.IsNullOrEmpty(sortOrder) || sortOrder == "date_asc") ? "date_desc" : "date_asc";
        ViewBag.AmountSortParm = (sortOrder == "amount_asc") ? "amount_desc" : "amount_asc";
        ViewBag.CurrentFilter = searchString;
        
        int pageSize = 5;                 
        int currentPage = pageNumber ?? 1;

        var transactions = _context.Transactions.ToList();
        
        if (!string.IsNullOrEmpty(searchString))
        {
            
            transactions = transactions.Where(t =>
                    t.Email.ToLower().Contains(searchString.ToLower())||t.TransactionId.ToLower().Contains(searchString.ToLower()))
                .ToList();
            
        }
        


        switch (sortOrder)
        {
            case "date_desc":
                transactions = transactions.OrderByDescending(t => t.CreatedAt).ToList();
                break;
            case "amount_desc":
                transactions = transactions.OrderByDescending(t => t.Amount).ToList();
                break;
            case "amount_asc":
                transactions = transactions.OrderBy(t => t.Amount).ToList();
                break;
            default:
                transactions = transactions.OrderBy(t => t.CreatedAt).ToList();
                break;
            
        }

        var paginatedList = PaginatedList<Transaction>.Create(transactions, currentPage, pageSize);
       
        return View(paginatedList);
    }

   
}