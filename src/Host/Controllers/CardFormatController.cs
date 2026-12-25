using Core.Contract.DTOs.CardFormat;
using Core.Contract.Interfaces;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Domain;

namespace Host.Controllers;

[Route("/api/[controller]")]
[ApiController]
public class CardFormatController(ICardFormat card) : ControllerBase
{
      [HttpGet("pagination")]
      public async Task<IActionResult> GetPaginationAsync([FromQuery]PaginationParams param)
      {
            var res = await card.GetPaginationAsync(param);
            return Ok(res);
      }

      [HttpGet("{guid}")]
      public async Task<IActionResult> GetByGuidAsync(Guid guid)
      {
            var res = await card.GetByGuidAsync(guid);
            return Ok(res);
      }

      [HttpPost]
      public async Task<IActionResult> CreateAsync([FromBody]CreateCardFormatDto dto)
      {
            var res = await card.CreateAsync(dto);
            return Ok(res);
      }

      [HttpDelete("{guid}")]
      public async Task<IActionResult> DeleteAsync(Guid guid)
      {
            var res = await card.DeleteByGuidAsync(guid);
            return Ok(res);
      }

      [HttpPut]
      public async Task<IActionResult> UpdateAsync([FromBody]UpdateCardFormatDto dto)
      {
            var res = await card.UpdateAsync(dto);
            return Ok(res);
      }
}