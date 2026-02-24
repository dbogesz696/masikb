using System.ComponentModel.DataAnnotations;
namespace GameStore.DTOS;

public record class CreateUgyfelekDto
(
[Required][StringLength(50)] string nev , 
[Required] string teloszam 
);
