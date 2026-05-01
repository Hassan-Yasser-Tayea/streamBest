using StreamBestApi.Models.Country;
using StreamBestBLL.DTOs;

namespace StreamBestApi.Mappers
{
    public static class CountryMapper
    {
        public static List<CountryModel> ToModel(List<CountryDTO> CountryDTOs)
        {
            List<CountryModel> countryModels = new List<CountryModel>();
            foreach(CountryDTO countryDTO in CountryDTOs)
            {
                CountryModel countryModel = new CountryModel()
                {
                    CountryID = countryDTO.CountryID,
                    CountryName = countryDTO.CountryName,
                };
                countryModels.Add(countryModel);
            }
            return countryModels;
        }
    }
}
