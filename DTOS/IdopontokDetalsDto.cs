using System.ComponentModel.DataAnnotations;
namespace GameStore.DTOS;

public record class IdopontokDetalsDto
(
      int id_idopontok,
      int id_massage,
      int id_ugyfelek,
      DateTime idopont 
);