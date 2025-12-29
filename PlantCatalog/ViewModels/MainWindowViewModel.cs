using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using PlantCatalog.Data;
using PlantCatalog.Models;

namespace PlantCatalog.ViewModels;


public partial class MainWindowViewModel : ViewModelBase
{
    

    
    [ObservableProperty]
    private ObservableCollection<Plant> _plants = new();

    
    [ObservableProperty]
    private ObservableCollection<PlantCategory> _categories = new();

    
    [ObservableProperty]
    private ObservableCollection<CareLevel> _careLevels = new();

    

    

    
    [ObservableProperty]
    private Plant? _selectedPlant;

    
    [ObservableProperty]
    private PlantCategory? _selectedCategory;

    
    [ObservableProperty]
    private CareLevel? _selectedCareLevel;

    

    

    
    [ObservableProperty]
    private string _searchText = string.Empty;

    
    [ObservableProperty]
    private bool _showOnlyAvailable;

    
    [ObservableProperty]
    private decimal? _minPrice;

    
    [ObservableProperty]
    private decimal? _maxPrice;

    

    

    
    public ObservableCollection<string> SortOptions { get; } = new()
    {
        "За назвою (А-Я)",
        "За назвою (Я-А)",
        "За ціною (зростання)",
        "За ціною (спадання)",
        "За датою (нові)",
        "За датою (старі)"
    };

    
    [ObservableProperty]
    private string _selectedSortOption = "За назвою (А-Я)";

    

    

    
    [ObservableProperty]
    private int _currentPage = 1;

    
    [ObservableProperty]
    private int _totalPages = 1;

    
    [ObservableProperty]
    private int _totalRecords;

    
    private const int PageSize = 5;

    
    [ObservableProperty]
private string _paginationInfo = string.Empty;

    

    

    [ObservableProperty] private string _editName = string.Empty;
    [ObservableProperty] private string _editScientificName = string.Empty;
    [ObservableProperty] private string _editDescription = string.Empty;
    [ObservableProperty] private decimal _editPrice;
    [ObservableProperty] private bool _editIsAvailable = true;
    [ObservableProperty] private PlantCategory? _editCategory;
    [ObservableProperty] private CareLevel? _editCareLevel;
    [ObservableProperty] private bool _isEditing;
    [ObservableProperty] private bool _isCreating;
    [ObservableProperty] private string _editFormTitle = "Додати рослину";

    

    
    public MainWindowViewModel()
    {
        
        PlantCatalogContext.Initialize();
        
        
        LoadCategories();
        LoadCareLevels();
        LoadPlants();
    }

    

    
    private void LoadCategories()
    {
        using var context = new PlantCatalogContext();
        var categories = context.Categories.OrderBy(c => c.Name).ToList();
        Categories = new ObservableCollection<PlantCategory>(categories);
    }

    
    private void LoadCareLevels()
    {
        using var context = new PlantCatalogContext();
        var levels = context.CareLevels.OrderBy(c => c.DifficultyRating).ToList();
        CareLevels = new ObservableCollection<CareLevel>(levels);
    }

    
    [RelayCommand]
    private void LoadPlants()
    {
        using var context = new PlantCatalogContext();

        
        IQueryable<Plant> query = context.Plants
            .Include(p => p.Category)
            .Include(p => p.CareLevel);

        

        
        if (SelectedCategory != null)
        {
            query = query.Where(p => p.CategoryId == SelectedCategory.Id);
        }

        
        if (SelectedCareLevel != null)
        {
            query = query.Where(p => p.CareLevelId == SelectedCareLevel.Id);
        }

        
        if (ShowOnlyAvailable)
        {
            query = query.Where(p => p.IsAvailable);
        }

        
        if (MinPrice.HasValue)
        {
            query = query.Where(p => p.Price >= MinPrice.Value);
        }
        if (MaxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= MaxPrice.Value);
        }

        
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var searchLower = SearchText.ToLower();
            query = query.Where(p => 
                p.Name.ToLower().Contains(searchLower) ||
                (p.ScientificName != null && p.ScientificName.ToLower().Contains(searchLower)) ||
                (p.Description != null && p.Description.ToLower().Contains(searchLower))
            );
        }

        
        TotalRecords = query.Count();
        TotalPages = (int)Math.Ceiling((double)TotalRecords / PageSize);
        if (TotalPages == 0) TotalPages = 1;
        if (CurrentPage > TotalPages) CurrentPage = TotalPages;
        if (CurrentPage < 1) CurrentPage = 1;

        
        query = SelectedSortOption switch
        {
            "За назвою (А-Я)" => query.OrderBy(p => p.Name),
            "За назвою (Я-А)" => query.OrderByDescending(p => p.Name),
            "За ціною (зростання)" => query.OrderBy(p => (double)p.Price),
            "За ціною (спадання)" => query.OrderByDescending(p => (double)p.Price),
            "За датою (нові)" => query.OrderByDescending(p => p.DateAdded),
            "За датою (старі)" => query.OrderBy(p => p.DateAdded),
            _ => query.OrderBy(p => p.Name)
        };

        
        var pagedPlants = query
            .Skip((CurrentPage - 1) * PageSize)
            .Take(PageSize)
            .ToList();

        Plants = new ObservableCollection<Plant>(pagedPlants);
        
        
        PaginationInfo = $"Сторінка {CurrentPage} з {TotalPages} (всього записів: {TotalRecords})";
    }

    

    

    
    [RelayCommand]
    private void ShowAddForm()
    {
        ClearEditForm();
        EditFormTitle = "Додати нову рослину";
        IsCreating = true;
        IsEditing = false;
    }

    
    [RelayCommand]
    private void ShowEditForm()
    {
        if (SelectedPlant == null) return;

        EditFormTitle = "Редагувати рослину";
        EditName = SelectedPlant.Name;
        EditScientificName = SelectedPlant.ScientificName ?? string.Empty;
        EditDescription = SelectedPlant.Description ?? string.Empty;
        EditPrice = SelectedPlant.Price;
        EditIsAvailable = SelectedPlant.IsAvailable;
        EditCategory = Categories.FirstOrDefault(c => c.Id == SelectedPlant.CategoryId);
        EditCareLevel = CareLevels.FirstOrDefault(c => c.Id == SelectedPlant.CareLevelId);
        
        IsEditing = true;
        IsCreating = false;
    }

    
    [RelayCommand]
    private void SavePlant()
    {
        if (string.IsNullOrWhiteSpace(EditName) || EditCategory == null || EditCareLevel == null)
            return;

        using var context = new PlantCatalogContext();

        if (IsCreating)
        {
            
            var plant = new Plant
            {
                Name = EditName,
                ScientificName = string.IsNullOrWhiteSpace(EditScientificName) ? null : EditScientificName,
                Description = string.IsNullOrWhiteSpace(EditDescription) ? null : EditDescription,
                Price = EditPrice,
                IsAvailable = EditIsAvailable,
                CategoryId = EditCategory.Id,
                CareLevelId = EditCareLevel.Id,
                DateAdded = DateTime.Now
            };
            context.Plants.Add(plant);
        }
        else if (IsEditing && SelectedPlant != null)
        {
            
            var plant = context.Plants.Find(SelectedPlant.Id);
            if (plant != null)
            {
                plant.Name = EditName;
                plant.ScientificName = string.IsNullOrWhiteSpace(EditScientificName) ? null : EditScientificName;
                plant.Description = string.IsNullOrWhiteSpace(EditDescription) ? null : EditDescription;
                plant.Price = EditPrice;
                plant.IsAvailable = EditIsAvailable;
                plant.CategoryId = EditCategory.Id;
                plant.CareLevelId = EditCareLevel.Id;
            }
        }

        context.SaveChanges();
        CancelEdit();
        LoadPlants();
    }

    
    [RelayCommand]
    private void DeletePlant()
    {
        if (SelectedPlant == null) return;

        using var context = new PlantCatalogContext();
        var plant = context.Plants.Find(SelectedPlant.Id);
        if (plant != null)
        {
            context.Plants.Remove(plant);
            context.SaveChanges();
        }

        SelectedPlant = null;
        LoadPlants();
    }

    
    [RelayCommand]
    private void DeleteCategory()
    {
        if (SelectedCategory == null) return;

        using var context = new PlantCatalogContext();
        var category = context.Categories
            .Include(c => c.Plants) 
            .FirstOrDefault(c => c.Id == SelectedCategory.Id);
        
        if (category != null)
        {
            context.Categories.Remove(category);
            context.SaveChanges();
        }

        LoadCategories();
        SelectedCategory = null;
        LoadPlants();
    }

    
    [RelayCommand]
    private void CancelEdit()
    {
        ClearEditForm();
        IsEditing = false;
        IsCreating = false;
    }

    
    private void ClearEditForm()
    {
        EditName = string.Empty;
        EditScientificName = string.Empty;
        EditDescription = string.Empty;
        EditPrice = 0;
        EditIsAvailable = true;
        EditCategory = null;
        EditCareLevel = null;
    }

    

    

    
    [RelayCommand]
    private void FirstPage()
    {
        CurrentPage = 1;
        LoadPlants();
    }

    
    [RelayCommand]
    private void PreviousPage()
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
            LoadPlants();
        }
    }

    
    [RelayCommand]
    private void NextPage()
    {
        if (CurrentPage < TotalPages)
        {
            CurrentPage++;
            LoadPlants();
        }
    }

    
    [RelayCommand]
    private void LastPage()
    {
        CurrentPage = TotalPages;
        LoadPlants();
    }

    

    

    
    [RelayCommand]
    private void ApplyFilters()
    {
        CurrentPage = 1;
        LoadPlants();
    }

    
    [RelayCommand]
    private void ClearFilters()
    {
        SelectedCategory = null;
        SelectedCareLevel = null;
        ShowOnlyAvailable = false;
        MinPrice = null;
        MaxPrice = null;
        SearchText = string.Empty;
        SelectedSortOption = "За назвою (А-Я)";
        CurrentPage = 1;
        LoadPlants();
    }

    
}
