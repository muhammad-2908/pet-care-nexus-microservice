// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Response model for paginated data
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Shared.Contracts.Common;

/// <summary>
/// Response model for paginated lists of data.
/// When you have a lot of records (like hundreds of pets), you don't want to return
/// them all at once. Pagination breaks them into manageable pages.
/// </summary>
/// <typeparam name="T">The type of items in the list</typeparam>
public class PagedResponse<T>
{
    /// <summary>
    /// The list of items for the current page.
    /// For example, if showing 20 items per page, this contains items 1-20, 21-40, etc.
    /// </summary>
    public List<T> Items { get; set; } = new();

    /// <summary>
    /// Which page number is currently being displayed.
    /// Page numbers start at 1 (first page is 1, not 0).
    /// </summary>
    public int PageNumber { get; set; }

    /// <summary>
    /// How many items are shown per page.
    /// For example, if PageSize is 20, each page shows 20 items.
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// Total number of items across all pages.
    /// For example, if there are 100 pets total, TotalCount is 100.
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// Total number of pages needed to show all items.
    /// Calculated by dividing TotalCount by PageSize (rounded up).
    /// For example: 95 items with 20 per page = 5 pages
    /// </summary>
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);

    /// <summary>
    /// Whether there's a previous page available.
    /// True if PageNumber is greater than 1.
    /// </summary>
    public bool HasPreviousPage => PageNumber > 1;

    /// <summary>
    /// Whether there's a next page available.
    /// True if current page is not the last page.
    /// </summary>
    public bool HasNextPage => PageNumber < TotalPages;

    /// <summary>
    /// Creates a new paged response.
    /// </summary>
    /// <param name="items">The items for this page</param>
    /// <param name="pageNumber">Current page number</param>
    /// <param name="pageSize">Number of items per page</param>
    /// <param name="totalCount">Total number of items across all pages</param>
    /// <example>
    /// var response = new PagedResponse&lt;Pet&gt;(pets, pageNumber: 1, pageSize: 20, totalCount: 100);
    /// // This creates page 1 of 5, showing items 1-20 out of 100 total
    /// </example>
    public PagedResponse(List<T> items, int pageNumber, int pageSize, int totalCount)
    {
        Items = items;
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalCount = totalCount;
    }

    /// <summary>
    /// Default constructor for serialization.
    /// </summary>
    public PagedResponse()
    {
    }
}
