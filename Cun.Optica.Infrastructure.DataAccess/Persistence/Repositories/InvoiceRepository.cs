using Cun.Optica.Core.Application.Const;
using Cun.Optica.Core.Application.DTOs;
using Cun.Optica.Core.Application.Services.Catalogs;
using Cun.Optica.Core.Application.Services.Inventory;
using Cun.Optica.Core.Application.Services.Invoice;
using Cun.Optica.Core.Application.Services.Pacient;
using Cun.Optica.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cun.Optica.Infrastructure.DataAccess.Persistence.Repositories
{
    public class InvoiceRepository(OpticsDbContext context, IPatientsRepository patientsRepository,
        IPrescriptionsRepository prescriptionsRepository, IInventoryRepository inventoryRepository,
        ICatalogsRepository catalogsRepository) : IInvoiceRepository
    {

        #region Globals
        private readonly OpticsDbContext _context = context;
        private readonly IPatientsRepository _patientsRepository = patientsRepository;
        private readonly IPrescriptionsRepository _prescriptionsRepository = prescriptionsRepository;
        private readonly IInventoryRepository _inventoryRepository = inventoryRepository;
        private readonly ICatalogsRepository _catalogsRepository = catalogsRepository;
        #endregion

        #region Methods Async
        public async Task<ApiResponse<string>> InsertInvoiceAsync(InvoiceRegisterDto invoiceRegisterDto)
        {
            var newInvoice = new Invoices()
            {
                IdPatient = invoiceRegisterDto.IdPatient,
                IdPrescription = invoiceRegisterDto.IdPrescription,
                IdLensType = invoiceRegisterDto.IdLensType,
                IdGlassesType = invoiceRegisterDto.IdGlassesType,
                IdPaymentMethod = invoiceRegisterDto.IdPaymentMethod,
                ConsultationFee = invoiceRegisterDto.ConsultationFee,
                TotalAmount = invoiceRegisterDto.TotalAmount,
                PaymentProofImage = invoiceRegisterDto.PaymentProofImage != null ? Convert.FromBase64String(invoiceRegisterDto.PaymentProofImage!) : null,
                ImageType = invoiceRegisterDto.ImageType,
                CreateDate = DateTime.Now
            };

            _context.Invoices.Add(newInvoice);
            await _context.SaveChangesAsync();

            return new ApiResponse<string>(true, ApplicationConst.InvoiceSuccess);
        }

        public async Task<ApiResponse<List<InvoiceDataDto>>> GetAllInvoiceByPatientAsync(int idPatient)
        {
            var getInvoice = await FindInvoicesByPatient(idPatient);
            if (getInvoice == null) return new ApiResponse<List<InvoiceDataDto>>(false, ApplicationConst.InvoiceNotFound);

            var invoices = new List<InvoiceDataDto>();

            foreach (var item in getInvoice!)
            {
                var invoice = new InvoiceDataDto()
                {
                    IdInvoice = item.IdInvoice,
                    IdPatient = item.IdPatient,
                    IdPrescription = item.IdPrescription,
                    IdLensType = item.IdLensType,
                    IdGlassesType = item.IdGlassesType,
                    IdPaymentMethod = item.IdPaymentMethod,
                    ConsultationFee = item.ConsultationFee,
                    TotalAmount = item.TotalAmount,
                    PaymentProofImage = item.PaymentProofImage != null ? Convert.ToBase64String(item.PaymentProofImage) : null,
                    ImageType = item.ImageType,
                    CreateDate = item.CreateDate,
                    Patients = (await _patientsRepository.GetPatientByIdAsync(item.IdPatient)).Data,
                    Prescriptions = item.IdPrescription != null
                        ? (await _prescriptionsRepository.GetAllPrescriptionsByPatient(item.IdPatient))
                            .Data?.FirstOrDefault(p => p.IdPrescription == item.IdPrescription)
                        : null,
                    LensTypes = item.IdLensType != null
                        ? (await _inventoryRepository.GetLensTypeByIdAsync((int)item.IdLensType)).Data
                        : null,
                    GlassesTypes = item.IdGlassesType != null
                        ? (await _inventoryRepository.GetGlassesTypeByIdAsync((int)item.IdGlassesType)).Data
                        : null,
                    PaymentMethods = (await _catalogsRepository.GetPaymentMethods()).Data?.FirstOrDefault(pm => pm.Id == item.IdPaymentMethod)
                };

                invoices.Add(invoice);
            }

            return new ApiResponse<List<InvoiceDataDto>>(true, ApplicationConst.Empty, invoices);
        }

        public async Task<ApiResponse<List<InvoiceDataDto>>> GetAllInvoicesAsync()
        {
            var getInvoice = await FindAllInvoices();
            if (getInvoice == null) return new ApiResponse<List<InvoiceDataDto>>(false, ApplicationConst.InvoiceNotFound);

            var invoices = new List<InvoiceDataDto>();

            foreach (var item in getInvoice!)
            {
                var invoice = new InvoiceDataDto()
                {
                    IdInvoice = item.IdInvoice,
                    IdPatient = item.IdPatient,
                    IdPrescription = item.IdPrescription,
                    IdLensType = item.IdLensType,
                    IdGlassesType = item.IdGlassesType,
                    IdPaymentMethod = item.IdPaymentMethod,
                    ConsultationFee = item.ConsultationFee,
                    TotalAmount = item.TotalAmount,
                    PaymentProofImage = item.PaymentProofImage != null ? Convert.ToBase64String(item.PaymentProofImage) : null,
                    ImageType = item.ImageType,
                    CreateDate = item.CreateDate,
                    Patients = (await _patientsRepository.GetPatientByIdAsync(item.IdPatient)).Data,
                    Prescriptions = item.IdPrescription != null
                        ? (await _prescriptionsRepository.GetAllPrescriptionsByPatient(item.IdPatient))
                            .Data?.FirstOrDefault(p => p.IdPrescription == item.IdPrescription)
                        : null,
                    LensTypes = item.IdLensType != null
                        ? (await _inventoryRepository.GetLensTypeByIdAsync((int)item.IdLensType)).Data
                        : null,
                    GlassesTypes = item.IdGlassesType != null
                        ? (await _inventoryRepository.GetGlassesTypeByIdAsync((int)item.IdGlassesType)).Data
                        : null,
                    PaymentMethods = (await _catalogsRepository.GetPaymentMethods()).Data?.FirstOrDefault(pm => pm.Id == item.IdPaymentMethod)
                };

                invoices.Add(invoice);
            }

            return new ApiResponse<List<InvoiceDataDto>>(true, ApplicationConst.Empty, invoices);
        }
        #endregion

        #region Consults DB
        private async Task<List<Invoices>?> FindInvoicesByPatient(int idPatient)
            => await _context.Invoices
                .Where(p => p.IdPatient == idPatient)
            .ToListAsync();

        private async Task<List<Invoices>?> FindAllInvoices()
            => await _context.Invoices.ToListAsync();
        #endregion
    }
}
