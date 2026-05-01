using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBLL.DTOs;
using StreamBestDAL.Entities;

namespace StreamBestBLL.Mappers
{
    public static  class GenreMapper
    {
        public static List<GenreDTO> ToDTO(List<GenreEntity> Genres)
        {
            List<GenreDTO> genreDTOs = new List<GenreDTO>();
            foreach(GenreEntity genre in Genres)
            {
                GenreDTO genreDTO = new GenreDTO()
                {
                    GenreID = genre.GenreID,
                    GenreName = genre.GenreName,
                };
                genreDTOs.Add(genreDTO);
            }
            return genreDTOs;
        }
    }
}
