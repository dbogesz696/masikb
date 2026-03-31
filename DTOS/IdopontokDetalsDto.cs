using System.ComponentModel.DataAnnotations;
namespace GameStore.DTOS;

public record class IdopontokDetalsDto
(
      int Id,
      int Id_massage,
      int Id_ugyfelek,
      DateTime MassaageIdopont 
);