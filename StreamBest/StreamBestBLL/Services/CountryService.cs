using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBLL.Interfaces;
using StreamBestDAL.Entities;
using StreamBestDAL.Repositeries;
using StreamBestBLL.Mappers;
using StreamBestBLL.DTOs;

namespace StreamBestBAL.Services
{
    public class CountryService : ICountryService
    {
        private readonly CountryRepositity _countryRepositiry;
        public CountryService(string connectionString) {
            _countryRepositiry=new CountryRepositity(connectionString); 
        }
        public async Task<List<CountryDTO>> GetCountries()
        {
            List<CountryEntity> countryEntities = await _countryRepositiry.GetAll();
            if(countryEntities.Count > 0)
            {
              
                return CountryMapper.ToDTO(countryEntities);
            }else
            {
                return null;
            }
        }
    }
}
