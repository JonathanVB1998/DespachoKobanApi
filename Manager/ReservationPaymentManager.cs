using Reservacion.Manager.IManager;
using Reservacion.Models.Dto;
using Reservacion.Models.Tables;
using Reservacion.Repository;
using Reservacion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Manager
{
    public class ReservationPaymentManager: BaseManager<ReservationPaymentDto, ReservationPayment>, IReservationPaymentManager
    {
        public readonly IReservationPaymentRepository _reservationPaymentRepository;

        public ReservationPaymentManager(IReservationPaymentRepository repository) : base(repository)
        {
            _reservationPaymentRepository = repository;
        }

        public override ReservationPayment AddConvert(ReservationPaymentDto viewModel)
        {
            return new ReservationPayment()
            {
                ReservationId = viewModel.ReservationId,
                TotalAmount = viewModel.TotalAmount,
                AmountPaid = viewModel.AmountPaid,
                PaymentMethodId = viewModel.PaymentMethodId,
                PaymentDate = viewModel.PaymentDate,
                CreatedDate = viewModel.CreatedDate
            };
        }

        public override ReservationPayment UpdatedConverter(ReservationPaymentDto viewModel, ReservationPayment entity)
        {
            entity.TotalAmount = viewModel.TotalAmount;
            entity.AmountPaid = viewModel.AmountPaid;
            entity.PaymentMethodId = viewModel.PaymentMethodId;
            entity.PaymentDate = viewModel.PaymentDate;

            return entity;
        }

        public override ReservationPaymentDto SingleConverter(ReservationPayment entity)
        {
            return new ReservationPaymentDto()
            {
                TotalAmount = entity.TotalAmount,
                AmountPaid = entity.AmountPaid,
                PaymentMethodId = entity.PaymentMethodId,
                PaymentDate = entity.PaymentDate
            };
        }

        public override List<ReservationPaymentDto> CollectionConverter(List<ReservationPayment> entities)
        {
            return entities.Select(p => new ReservationPaymentDto()
            {
                TotalAmount = p.TotalAmount,
                AmountPaid = p.AmountPaid,
                PaymentMethodId = p.PaymentMethodId,
                PaymentDate = p.PaymentDate
            }).ToList();
        }
    }
}