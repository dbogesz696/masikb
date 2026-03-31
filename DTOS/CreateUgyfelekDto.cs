using System.ComponentModel.DataAnnotations;
namespace GameStore.DTOS;

public record class CreateUgyfelekDto
(
[Required][StringLength(50)] string Nev , 
[Required] string Telefonszam 
);
