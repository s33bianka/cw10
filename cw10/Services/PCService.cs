using cw10.Config;
using cw10.DTOs;
using cw10.Models;
using Microsoft.EntityFrameworkCore;

namespace cw10.Services;

public class PCsService : IPCService
    {
        private readonly AppDbContext _context;

        public PCsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PCReturnDto>> GetAllPCsAsync()
        {
            return await _context.PCs
                .Select(p => new PCReturnDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Weight = p.Weight,
                    Warranty = p.Warranty,
                    CreatedAt = p.CreatedAt,
                    Stock = p.Stock
                })
                .ToListAsync();
        }

        public async Task<PCWithComponentsDto?> GetPCWithComponentsAsync(int id)
        {
            var pc = await _context.PCs
                .Include(p => p.PCComponents)
                    .ThenInclude(pc => pc.Component)
                        .ThenInclude(c => c.ComponentManufacturer)
                .Include(p => p.PCComponents)
                    .ThenInclude(pc => pc.Component)
                        .ThenInclude(c => c.ComponentType)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pc == null) return null;

            return new PCWithComponentsDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock,
                Components = pc.PCComponents.Select(pcc => new PCComponentDto
                {
                    Amount = pcc.Amount,
                    Component = new ComponentDetailsDto
                    {
                        Code = pcc.Component.Code.Trim(),
                        Name = pcc.Component.Name,
                        Description = pcc.Component.Description,
                        Manufacturer = new ManufacturerDto
                        {
                            Id = pcc.Component.ComponentManufacturer.Id,
                            Abbreviation = pcc.Component.ComponentManufacturer.Abbreviation,
                            FullName = pcc.Component.ComponentManufacturer.FullName,
                            FoundationDate = pcc.Component.ComponentManufacturer.FoundationDate.ToString("yyyy-MM-dd")
                        },
                        Type = new TypeDto
                        {
                            Id = pcc.Component.ComponentType.Id,
                            Abbreviation = pcc.Component.ComponentType.Abbreviation,
                            Name = pcc.Component.ComponentType.Name
                        }
                    }
                }).ToList()
            };
        }

        public async Task<PCReturnDto> CreatePCAsync(CreateUpdateDto dto)
        {
            var newPc = new PC
            {
                Name = dto.Name,
                Weight = dto.Weight,
                Warranty = dto.Warranty,
                CreatedAt = dto.CreatedAt,
                Stock = dto.Stock
            };

            _context.PCs.Add(newPc);
            await _context.SaveChangesAsync();

            return new PCReturnDto
            {
                Id = newPc.Id,
                Name = newPc.Name,
                Weight = newPc.Weight,
                Warranty = newPc.Warranty,
                CreatedAt = newPc.CreatedAt,
                Stock = newPc.Stock
            };
        }

        public async Task<bool> UpdatePCAsync(int id, CreateUpdateDto dto)
        {
            var existingPc = await _context.PCs.FindAsync(id);
            if (existingPc == null) return false;

            existingPc.Name = dto.Name;
            existingPc.Weight = dto.Weight;
            existingPc.Warranty = dto.Warranty;
            existingPc.CreatedAt = dto.CreatedAt;
            existingPc.Stock = dto.Stock;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePCAsync(int id)
        {
            var pc = await _context.PCs.FindAsync(id);
            if (pc == null) return false;

            _context.PCs.Remove(pc);
            await _context.SaveChangesAsync();
            return true;
        }
    }