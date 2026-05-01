using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBAL.Services;
using StreamBestBLL.DTOs;
using StreamBestDAL.Entities;

namespace StreamBestBLL.Interfaces
{
    public interface ICountryService
    {
         Task<List<CountryDTO>> GetCountries();
    }
}
