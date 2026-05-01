using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBLL.DTOs;
using StreamBestDAL.Entities;

namespace StreamBestBLL.Mappers
{
    public static class CountryMapper
    {
        public static List<CountryDTO> ToDTO(List<CountryEntity> countryEntities)
        {
            List<CountryDTO> countryDTOs = new List<CountryDTO>();
            foreach (CountryEntity entity in countryEntities)
            {
                CountryDTO countryDTO = new CountryDTO()
                {
                    CountryID = entity.CountryID,
                    CountryName = entity.CountryName,
                };
                countryDTOs.Add(countryDTO);
            }
            return countryDTOs;
        }
    }
}
