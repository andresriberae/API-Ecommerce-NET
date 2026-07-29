using System.Security.Claims;
using AutoMapper;
using Ecommerce.Models;
using Ecommerce.Models.Dtos;
using Ecommerce.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AddressController : ControllerBase
    {
        private readonly IAddressRepository _addressRepository;
        private readonly IMapper _mapper;

        public AddressController(IAddressRepository addressRepository, IMapper mapper)
        {
            _addressRepository = addressRepository;
            _mapper = mapper;
        }


        // OBTENER TODAS LAS DIRECCIONES (SOLO ADMIN)
        [Authorize(Roles = "ADMIN")]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] // El usuario no esta autorizado a acceder a este recurso
        [ProducesResponseType(StatusCodes.Status200OK)] // si se pudo devolver la lista
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<IEnumerable<AddressDto>> GetAddresses()
        {
            var addresses = _addressRepository.GetAddresses();
            var addressesDto = _mapper.Map<List<AddressDto>>(addresses);
            return Ok(addressesDto);
        }

        // CUSTOMER
        // OBTENER MIS DIRECCIONES
        [HttpGet("my-addresses")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] // El usuario no esta autorizado a acceder a este recurso
        [ProducesResponseType(StatusCodes.Status200OK)] // si se pudo devolver la lista
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<IEnumerable<AddressDto>> MyAddress()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var addresses = _addressRepository.GetAddressesByUser(userId!);
            var addressesDto = new List<AddressDto>();
            foreach (var address in addresses)
            {
                addressesDto.Add(_mapper.Map<AddressDto>(address));
            }
            return Ok(addressesDto);
        }

        // OBTENER UNA DIRECCION POR SU ID
        [HttpGet("{id:int}", Name = "GetAddress")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<AddressDto> GetAddress(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var address = _addressRepository.GetAddress(id);
            if (address == null)
                return NotFound();
            // Solo el propietario o un ADMIN pueden verla
            if (address.UserId != userId && !User.IsInRole("ADMIN"))
                return Forbid();
            return Ok(_mapper.Map<AddressDto>(address));
        }

        // CREAR O AGREGAR UNA DIRECCION
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult CreateAddress([FromBody] CreateAddressDto createAddressDto)
        {
            if (createAddressDto == null)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var address = _mapper.Map<Address>(createAddressDto);
            address.UserId = userId!;

            // Si es la primera dirección del usuario,
            // automáticamente será la dirección predeterminada.
            var userAddresses = _addressRepository.GetAddressesByUser(userId!);

            if (!userAddresses.Any())
            {
                address.IsDefault = true;
            }

            if (!_addressRepository.CreateAddress(address))
            {
                ModelState.AddModelError("CustomError", $"Algo salio mal al guardar el registro {address.City}");
                return StatusCode(500, ModelState);
            }

            var addressDto = _mapper.Map<AddressDto>(address);

            return CreatedAtRoute(
                "GetAddress",
                new { id = address.Id },
                addressDto);
        }

        // ACTUALIZAR UNA DIRECCION
        [HttpPut("{id:int}", Name = "UpdateAddress")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult UpdateAddress(int id, [FromBody] UpdateAddressDto updateAddressDto)
        {
            var address = _addressRepository.GetAddress(id);

            if (address == null)
                return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (address.UserId != userId && !User.IsInRole("ADMIN"))
                return Forbid();

            _mapper.Map(updateAddressDto, address);

            if (!_addressRepository.UpdateAddress(address))
            {
                ModelState.AddModelError("CustomError", "No se pudo actualizar.");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }

        [HttpPatch("{id:int}/default")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult SetDefaultAddress(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var address = _addressRepository.GetAddress(id);

            if (address == null)
                return NotFound();

            if (address.UserId != userId && !User.IsInRole("ADMIN"))
                return Forbid();

            if (!_addressRepository.SetDefaultAddress(id, address.UserId))
                return BadRequest();

            return NoContent();
        }

        // ELIMINAR UNA DIRECCION
        [HttpDelete("{id:int}", Name = "DeleteAddress")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult DeleteAddress(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var address = _addressRepository.GetAddress(id);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            if (address!.UserId != userId && !User.IsInRole("ADMIN"))
                return Forbid();
            if (address.IsDefault)
            {
                return BadRequest("No puedes eliminar la dirección predeterminada. Selecciona otra dirección como predeterminada primero.");
            }
            if (!_addressRepository.DeleteAddress(address))
            {
                ModelState.AddModelError("CustomError", $"Algo salio mal al eliminar el registro {address.City}");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }
    }
}
