namespace MedExchange.BAL.Domains.Categories.Concretes.Repositories;

public class CategoriesRepository : BaseRepository<Common.Entities.Categories>, ICategoriesRepository
{
    public CategoriesRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<List<CategoriesForReadDto>> GetAllCategories()
    {
        IQueryable<CategoriesForReadDto> diagnosisQuery = _table
            .AsNoTracking()
            .Select(d => new CategoriesForReadDto
            {
                Key = d.Key,
                ParentId = d.ParentId,
                Name = d.Name,
                Description = d.Description,
                IsSelectable = d.IsSelectable
            }).OrderBy(c => c.Name);

        return await diagnosisQuery.ToListAsync();
    }

    public async Task<List<Guid>> GetAllChildCategoryIdsAsync(string parentKey)
    {
        var allCategories = await _table
            .AsNoTracking()
            .Select(c => new { c.Id, c.Key, c.ParentId })
            .ToListAsync();

        var result = new HashSet<Guid>();

        var parentCategory = allCategories.FirstOrDefault(c => c.Key == parentKey);
        if (parentCategory != null)
            result.Add(parentCategory.Id);

        void AddChildren(string currentParentKey)
        {
            var children = allCategories
                .Where(c => c.ParentId == currentParentKey)
                .ToList();

            foreach (var child in children)
            {
                if (result.Add(child.Id))
                    AddChildren(child.Key);
            }
        }

        AddChildren(parentKey);

        return result.ToList();
    }

    /// <summary>
    /// Returns a flat distinct list of all child categories (and their descendants)
    /// for the provided parent category keys. Includes the parent keys themselves.
    /// </summary>
    public async Task<List<string>> GetAllChildrenIncludingSelfAsync(HashSet<string> parentCategoryKeys)
    {
        if (parentCategoryKeys == null || parentCategoryKeys.Count == 0)
            return new List<string>();

        // Step 1: Load all categories (Key + ParentId)
        var allCategories = await _table
            .AsNoTracking()
            .Select(c => new { c.Key, c.ParentId })
            .ToListAsync();

        // Step 2: Build a lookup from ParentId to list of children
        var childrenLookup = allCategories
            .GroupBy(c => c.ParentId)
            .ToDictionary(g => g.Key, g => g.Select(c => c.Key).ToList(), StringComparer.OrdinalIgnoreCase);

        // Step 3: Build the result set
        var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        void AddChildrenRecursively(string parentKey)
        {
            if (!result.Add(parentKey))
                return; // already processed

            if (childrenLookup.TryGetValue(parentKey, out var children))
            {
                foreach (var childKey in children)
                {
                    AddChildrenRecursively(childKey);
                }
            }
        }

        // Step 4: For each provided parent key, gather all descendants
        foreach (var parentKey in parentCategoryKeys)
        {
            AddChildrenRecursively(parentKey);
        }

        return result.ToList();
    }

    /// <summary>
    /// Returns a flat distinct list of the provided categories and all their ancestor categories
    /// (walks up the tree until ParentId is null).
    /// </summary>
    public async Task<List<string>> GetAllAncestorsIncludingSelfAsync(HashSet<string> categoryKeys)
    {
        if (categoryKeys == null || categoryKeys.Count == 0)
            return new List<string>();

        //Step 1: Load all categories (key + parent)
        var allCategories = await _table
            .AsNoTracking()
            .Select(c => new { c.Key, c.ParentId })
            .ToListAsync();

        //Step 2: Build dictionary for quick lookups
        var parentMap = allCategories.ToDictionary(c => c.Key, c => c.ParentId);

        //Step 3: Build result set
        var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var key in categoryKeys)
        {
            var current = key;

            // Walk upward through the hierarchy
            while (!string.IsNullOrEmpty(current) && result.Add(current))
            {
                if (!parentMap.TryGetValue(current, out var parentId))
                    break;

                current = parentId;
            }
        }

        return result.ToList();
    }
}