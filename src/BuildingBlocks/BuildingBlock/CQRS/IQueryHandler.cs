using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlock.CQRS
{
    /// <summary>
    ///  IRequestHandler<TQuery, TResponse>
    /// </summary>
    /// <typeparam name="TQuery">TQuery</typeparam>
    /// <typeparam name="TResponse">TResponse</typeparam>
    public interface IQueryHandler<in TQuery, TResponse>
        : IRequestHandler<TQuery, TResponse>
        where TQuery : IQuery<TResponse>
        where TResponse : notnull
    {
    }

}
