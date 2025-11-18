using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinLightSA.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace FinLightSA.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BankController : ControllerBase
{
    private readonly IBankService _bankService;
    private readonly IStitchService _stitchService;
    private readonly ISupabaseService _supabase;
    private readonly IAICategoryService _aiCategoryService;

    public BankController(IBankService bankService, IStitchService stitchService, ISupabaseService supabase, IAICategoryService aiCategoryService)
    {
        _bankService = bankService;
        _stitchService = stitchService;
        _supabase = supabase;
        _aiCategoryService = aiCategoryService;
    }

    private Guid GetBusinessId() => Guid.Parse(User.FindFirstValue("business_id") ?? throw new UnauthorizedAccessException());
    private Guid GetUserId() => Guid.Parse(User.FindFirstValue("sub") ?? throw new UnauthorizedAccessException());

    [HttpPost("upload-statement")]
    public async Task<IActionResult> UploadStatement([FromForm] Microsoft.AspNetCore.Http.IFormFile statementFile)
    {
        if (statementFile == null) return BadRequest("Statement file is required");
        
        var statement = await _bankService.UploadBankStatementAsync(GetBusinessId(), GetUserId(), statementFile);
        return Ok(statement);
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions()
    {
        var transactions = await _bankService.GetTransactionsAsync(GetBusinessId());
        return Ok(transactions);
    }

    [HttpGet("connect")]
    public async Task<IActionResult> ConnectBank()
    {
        var authUrl = await _stitchService.GetAuthorizationUrlAsync(GetBusinessId());
        return Ok(new { AuthorizationUrl = authUrl });
    }

    [HttpGet("callback")]
    public IActionResult BankCallback([FromQuery] string code, [FromQuery] string state)
    {
        var businessId = Guid.Parse(state);
        // Exchange code for access token and store
        // Fetch initial transactions
        return Redirect("/dashboard");
    }

    [HttpPost("sync-transactions")]
    public async Task<IActionResult> SyncTransactions([FromBody] string accountId)
    {
        var transactions = await _stitchService.FetchTransactionsAsync(accountId);
        
        foreach (var txn in transactions)
        {
            // Categorize with AI
            txn.AiCategory = await _aiCategoryService.PredictCategoryAsync(txn.Description, txn.Amount);
            await _supabase.InsertAsync("bank_transactions", txn);
        }
        
        return Ok(new { TransactionsImported = transactions.Count });
    }
}