using System;
using System.Diagnostics;
using System.IO;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CommunityToolkit.Mvvm.Input;
using TransitCityPathfinder.Services;
using TransitLibrary.Map;

namespace TransitCityPathfinder.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public string Greeting { get; } = "Welcome to Avalonia!";
    

    private readonly MapImageGenerator _generator;
    
    private Graph _mapGraph;
    
    public string YardstickText {get; set; } ="Yardstick: 200m";

    public float CenterX { get; set; }
    public float CenterY {get; set; }

    public float Scale { get; set; } = 1.0f;

    private int _selectedNode = -1;
    private int _selectedConnection = -1;
    
    
    public MainWindowViewModel()
    {
        
        Stream mapStream = AssetLoader.Open(new Uri("avares://TransitCityPathfinder/Assets/map.png"));
        _mapGraph = new Graph();
        Load("Skanderborg");
        _generator = new MapImageGenerator(mapStream);
    }
    
    public Bitmap MapBitmap
    { 
        get
        {
            Debug.WriteLine("CALL PNG CONVERTER");
            var pngStream = _generator.AsPngImage(_mapGraph,CenterX, CenterY,Scale,_selectedNode,_selectedConnection);
            return new Bitmap(pngStream);
        }
    }

    [RelayCommand]
    private void MoveMapLeft()
    {
        CenterX -= 100/Scale;
        OnPropertyChanged(nameof(CenterX));
        OnPropertyChanged(nameof(MapBitmap));
    }

    [RelayCommand]
    private void MoveMapRight()
    {
        CenterX += 100/Scale;
        OnPropertyChanged(nameof(CenterX));
        OnPropertyChanged(nameof(MapBitmap));
    }

    [RelayCommand]
    private void MoveMapUp()
    {
        CenterY -= 100/Scale;
        OnPropertyChanged(nameof(CenterY));
        OnPropertyChanged(nameof(MapBitmap));
    }

    [RelayCommand]
    private void MoveMapDown()
    {
        CenterY += 100/Scale;
        OnPropertyChanged(nameof(CenterY));
        OnPropertyChanged(nameof(MapBitmap));
    }

    [RelayCommand]
    private void MoveMapIn()
    {
        Scale *= 2;
        OnPropertyChanged(nameof(Scale));
        OnPropertyChanged(nameof(MapBitmap));
        YardstickText = $"Yardstick: {200/Scale}m";
        OnPropertyChanged(nameof(YardstickText));
    }

    [RelayCommand]
    private void MoveMapOut()
    {
        Scale *= 0.5f;
        OnPropertyChanged(nameof(Scale));
        OnPropertyChanged(nameof(MapBitmap));
        YardstickText = $"Yardstick: {200/Scale}m";
        OnPropertyChanged(nameof(YardstickText));
    }

    private void Load(string saveFileName)
    {
        //Get windows appdata, or linux .local, or mac application support
        string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string myAppDataFolder = Path.Combine(appDataPath, "TransitCity");
        Directory.CreateDirectory(myAppDataFolder);
        
        string outputPath = Path.ChangeExtension(Path.Combine(myAppDataFolder, saveFileName),".xml");
        
        Console.WriteLine($"Loading graph as {outputPath}");
        try
        {
            _mapGraph.Load(outputPath);
        }
        catch (Exception ex)
        {
            //Didn't work... since the loading fails safe, there is no need to clean up the map
            Console.WriteLine($"Could not load graph, error: {ex.Message}");
        }
        OnPropertyChanged(nameof(MapBitmap));
    }
    
}