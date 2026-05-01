using StreamBestApi.Models;
using StreamBestBLL.DTOs;
namespace StreamBestApi.Mappers
{
    public static  class GenreMapper
{
        public static List<GenreModel> ToModel(List<GenreDTO> genreDTOs)
        {
            List<GenreModel> genreModels = new List<GenreModel>();

            foreach (GenreDTO genreDTO in genreDTOs)
            {
                GenreModel genreModel = new GenreModel()
                {
                    GenreID = genreDTO.GenreID,
                    GenreName = genreDTO.GenreName,
                };
                genreModels.Add(genreModel);
            }
            return genreModels;
    }   }
}


