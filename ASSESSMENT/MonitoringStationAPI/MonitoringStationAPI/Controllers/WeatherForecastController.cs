using Microsoft.AspNetCore.Mvc;
using System;
using MonitoringStationAPI.Model;
using MonitoringStationAPI.Service;
using MonitoringStationAPI.Data;

namespace MonitoringStationAPI.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class MonitoringStationAPI : ControllerBase
    {
        private readonly DatabaseService _databaseService;
        private readonly WarningMessageClass _warningMessage;
        public MonitoringStationAPI(DatabaseService databaseService, WarningMessageClass warningMessage) {

            _databaseService = databaseService;
            _warningMessage = warningMessage;
        }

         [HttpGet("getsensorbyname/{sensorName}")]
        public async Task<ActionResult<IEnumerable<DBModel>>> GetSensorByName(string sensorName)
        {
            
                if (sensorName == null)
                {
                    return NotFound();
                }
                return await _databaseService.FindByNameAsync(sensorName);
        }

        [HttpPost("temperature")]
        public async Task<IActionResult> AddTemperatureData(double[] readings) {
            DBModel dbData  =  new DBModel("Temperature", readings, "°C");
            await _databaseService.InsertOneAsync(dbData);
            _warningMessage.threshold(readings, "Temperature");
            return Ok(dbData);
        }

         [HttpPost("rainfall")]
        public async Task<IActionResult> AddRainfallData(double[] readings) {
             DBModel dbData  =  new DBModel("Rainfall", readings, "mm");
            await _databaseService.InsertOneAsync(dbData);
            _warningMessage.threshold(readings, "Rainfall");
            return Ok(dbData);
        }

         [HttpPost("humidity")]
        public async Task<IActionResult> AddHumidityData(double[] readings) {
            DBModel dbData  =  new DBModel("Humidity", readings, "%");
            await _databaseService.InsertOneAsync(dbData);
            _warningMessage.threshold(readings, "Humidity");
            return Ok(dbData);
        }

         [HttpPost("airpollution")]
        public async Task<IActionResult> AddAirPollutionData(double[] readings) {
            DBModel dbData  =  new DBModel("AirPollution", readings, "Air Quality Index AQI");
            await _databaseService.InsertOneAsync(dbData);
            _warningMessage.threshold(readings, "AirPollution");
            return Ok(dbData);
        }

         [HttpPost("co2emissions")]
        public async Task<IActionResult> AddCO2EmissionsData(double[] readings) {
            DBModel dbData  =  new DBModel("CO2Emissions", readings, "tonnes of carbon dioxide equivalent t CO2e");
            await _databaseService.InsertOneAsync(dbData);
            _warningMessage.threshold(readings, "CO2Emissions");
            return Ok(dbData);
        }
    }
}
