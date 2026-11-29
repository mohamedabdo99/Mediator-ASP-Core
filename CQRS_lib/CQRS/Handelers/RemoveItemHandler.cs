using CQRS_lib.CQRS.Commands;
using CQRS_lib.Data;
using CQRS_lib.Data.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_lib.CQRS.Handelers
{
    public class RemoveItemHandler : IRequestHandler<RemoveItemCommand, Items>
    {
        AppDbContext _db;

        public RemoveItemHandler(AppDbContext db)
        {
            _db = db;
            
        }
        public async Task<Items> Handle(RemoveItemCommand request, CancellationToken cancellationToken)
        {
           var item =  _db.Items.Where(i => i.Id == request.id).FirstOrDefault();
            _db.Remove(item);
            _db.SaveChanges();
            return await Task.FromResult(item);

        }
    }
}
