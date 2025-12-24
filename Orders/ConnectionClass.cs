using Orders.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orders
{
    internal class ConnectionClass
    {
        private static AppDbContext? _context;

        public static AppDbContext GetContext()
        {
            if (_context == null)
            {
                _context = new AppDbContext();
            }
            return _context;
        }

        public static void DisposeContext()
        {
            _context?.Dispose();
            _context = null;
        }
    }
}
