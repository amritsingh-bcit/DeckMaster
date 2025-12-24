using System.Transactions;
using DeckMaster.Data;
using DeckMaster.ViewModels;
using Microsoft.EntityFrameworkCore;
using Transaction = DeckMaster.Models.Transaction;

namespace DeckMaster.Repositories;

public class TransactionRepo
{
    private ApplicationDbContext _context;

    public TransactionRepo(ApplicationDbContext context)
    {
        _context = context;
    }

    public  IEnumerable<Transaction> GetAll()
    {
        return  _context.Transactions.ToList();
    }
}