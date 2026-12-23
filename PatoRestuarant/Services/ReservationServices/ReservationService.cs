using PatoRestuarant.Models;
using PatoRestuarant.Models.ViewModels;
using PatoRestuarant.Repositories.AdminTableRepositories;
using PatoRestuarant.Repositories.ReservationRepositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PatoRestuarant.Services.ReservationServices
{
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly ITableRepository _tableRepository;

        public ReservationService(IReservationRepository reservationRepository, ITableRepository tableRepository)
        {
            _reservationRepository = reservationRepository;
            _tableRepository = tableRepository;
        }

        public IEnumerable<Reservation> GetAllReservations()
        {
            return _reservationRepository.GetAll();
        }

        public Reservation? GetReservation(int id)
        {
            return _reservationRepository.GetById(id);
        }

        public void ChangeStatus(Reservation res, ReservationStatus status)
        {
            if (res != null)
            {
                if (res.TableId.HasValue)
                {
                    var table = _tableRepository.GetById(res.TableId.Value);
                    if (table != null)
                    {
                        table.IsActive = true;
                        _tableRepository.Update(table);
                    }
                }

                res.Status = status;
                res.TableId = null;
                _reservationRepository.Update(res);
            }
        }
        public ConfirmReservationViewModel GetAvailableTables(Reservation res)
        {
            var tables = _tableRepository.GetTablesWithCapacity(res.GuestCount);
            ConfirmReservationViewModel model = new()
            {
                Reservation = res,
                Tables = tables
            };
            return model;
        }

        public void EditReservation(Reservation reservation)
        {
            _reservationRepository.Update(reservation);
        }

        public void RemoveReservation(int id)
        {
            var res = _reservationRepository.GetById(id);
            if (res != null)
            {
                _reservationRepository.Delete(res);
            }
        }

        // (Pending or Confirmed)
        public IEnumerable<Reservation> GetActiveUserReservations(int userId)
        {
            return _reservationRepository.GetByUserId(userId)
                .Where(r => r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Confirmed);
        }

        // (Completed or Cancelled)
        public IEnumerable<Reservation> GetUserReservationHistory(int userId)
        {
            return _reservationRepository.GetByUserId(userId)
                .Where(r => r.Status == ReservationStatus.Completed || r.Status == ReservationStatus.Cancelled);
        }

        public bool CancelUserReservation(int reservationId, int userId)
        {
            var res = _reservationRepository.GetById(reservationId);
            if (res == null || res.UserId != userId) return false;

            if (res.Status == ReservationStatus.Pending || res.Status == ReservationStatus.Confirmed)
            {
                res.Status = ReservationStatus.Cancelled;
                _reservationRepository.Update(res);
                return true;
            }
            return false;
        }

        
        public bool ReorderReservation(int reservationId, int userId)
        {
            var oldRes = _reservationRepository.GetById(reservationId);
            if (oldRes == null || oldRes.UserId != userId) return false;

            var newRes = new Reservation
            {
                CustomerName = oldRes.CustomerName,
                CustomerPhone = oldRes.CustomerPhone,
                CustomerEmail = oldRes.CustomerEmail,
                ReservationDate = DateTime.Now.AddDays(1), 
                StartTime = oldRes.StartTime,
                EndTime = oldRes.EndTime,
                GuestCount = oldRes.GuestCount,
                SpecialNotes = oldRes.SpecialNotes,
                Status = ReservationStatus.Pending, 
                UserId = userId,
                TableId = oldRes.TableId,
                CreatedAt = DateTime.Now
            };

            _reservationRepository.Add(newRes);
            return true;
        }

        public void AddReservation(Reservation reservation)
        {
            _reservationRepository.Add(reservation);
        }
        public Reservation? GetReservationForEdit(int id, int userId)
        {
            var reservation = _reservationRepository.GetById(id);

            if (reservation == null || reservation.UserId != userId) return null;

            if (reservation.Status != ReservationStatus.Pending && reservation.Status != ReservationStatus.Confirmed)
            {
                return null;
            }

            return reservation;
        }

        public bool UpdateReservation(EditReservationViewModel model, int userId)
        {
            var reservation = _reservationRepository.GetById(model.Id);

            if (reservation == null || reservation.UserId != userId) return false;

            if (reservation.Status != ReservationStatus.Pending && reservation.Status != ReservationStatus.Confirmed)
            {
                return false;
            }

            reservation.ReservationDate = model.ReservationDate;
            reservation.StartTime = model.StartTime;
            reservation.EndTime = model.EndTime;
            reservation.GuestCount = model.GuestCount;

            _reservationRepository.Update(reservation);

            return true;
        }
    }
}