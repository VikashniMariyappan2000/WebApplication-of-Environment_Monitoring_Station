using SensorProject.Services;
using System.Timers;
using System;
using System.Text;
using SensorProject.Models;
using System.Threading;
using System.Net.Http;
using Newtonsoft.Json;
using System.Security.Cryptography.X509Certificates;

namespace SensorAPI.Services;

public class SystemTicker : BackgroundService
{

    private System.Timers.Timer _timer = new System.Timers.Timer();
    private readonly IHttpClientFactory _httpClientFactory;

    public SystemTicker(IHttpClientFactory httpClientFactory) =>
        _httpClientFactory = httpClientFactory;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        TimerForHalfHour();
        TimerForHour();
        TimerForTwoHours();
    }


    public void TimerForHalfHour(){

        _timer = new System.Timers.Timer();
        _timer.Interval = 1800000;
        _timer.Elapsed += TemperatureEvent;
        _timer.Elapsed += RainfallEvent;
        _timer.AutoReset = true;
        _timer.Enabled = true;
    }
  
    public void TimerForHour(){

        _timer = new System.Timers.Timer();
        _timer.Interval = 3600000; 
        _timer.Elapsed += HumidityEvent;
        _timer.Elapsed += AirPollutionEvent;
        _timer.AutoReset = true;
        _timer.Enabled = true;
    }

    private void TimerForTwoHours(){
        _timer = new System.Timers.Timer();
        _timer.Interval = 1800000;
        _timer.Elapsed += CO2EmissionsEvent;
        _timer.AutoReset = true;
        _timer.Enabled = true;
    }

    public async void TemperatureEvent(Object? source, ElapsedEventArgs e){

        try
        {
            var httpClient = _httpClientFactory.CreateClient();
            double[] data = Temperature.getTemperatureData();
            string url = "http://localhost:5100/MonitoringStationAPI/temperature";
            // string url = "https://localhost:7077/MonitoringStationAPI/temperature"; //to be  checked
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync(url, content);

            response.EnsureSuccessStatusCode(); // Throws exception if not successful
            Console.WriteLine($"data : {response.Content.ReadAsStringAsync()}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message, "Error in Connection");
        }

        
    }

    public async void RainfallEvent(Object? source, ElapsedEventArgs e)
    {
        try
        {
            var httpClient = _httpClientFactory.CreateClient();
            double[] data = Rainfall.getRainfallData();
            string url = "http://localhost:5100/MonitoringStationAPI/rainfall";
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync(url, content);

            response.EnsureSuccessStatusCode();
        } 

        catch (Exception ex)
        {
            Console.WriteLine(ex.Message, "Error in Connection");
        }
    }

    public async void HumidityEvent(Object? source, ElapsedEventArgs e){
        var httpClient = _httpClientFactory.CreateClient();
        double[] data = Humidity.getHumidityData();
        string url = "http://localhost:5100/MonitoringStationAPI/humidity"; //to be  checked
        var json = JsonConvert.SerializeObject(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await httpClient.PostAsync(url, content);

        response.EnsureSuccessStatusCode();
    }

    public async void AirPollutionEvent(Object? source, ElapsedEventArgs e){
        var httpClient = _httpClientFactory.CreateClient();
        double[] data = AirPollution.getAirPollutionData();
        string url = "http://localhost:5100/MonitoringStationAPI/airpollution"; //to be  checked
        var json = JsonConvert.SerializeObject(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await httpClient.PostAsync(url, content);

        response.EnsureSuccessStatusCode();
    }

    public async void CO2EmissionsEvent(Object? source, ElapsedEventArgs e)
    {
        var httpClient = _httpClientFactory.CreateClient();
        double[] data = CO2Emissions.getcO2EmissionsData();
        string url = "http://localhost:5100/MonitoringStationAPI/co2emissions"; //to be  checked
        var json = JsonConvert.SerializeObject(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await httpClient.PostAsync(url, content);

        response.EnsureSuccessStatusCode();
    }
}

