using System;
using System.Linq;
using System.Windows.Forms;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    internal static class GridFilter
    {
        public static void Apply(DataGridView grid, Func<DataGridViewRow, bool> predicate)
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                row.Visible = predicate(row);
            }
        }

        public static string Cell(DataGridViewRow row, int index)
        {
            return row.Cells[index].Value?.ToString() ?? string.Empty;
        }

        public static string Text(DataGridViewRow row)
        {
            return string.Join(" ", row.Cells.Cast<DataGridViewCell>().Select(cell => cell.Value?.ToString()));
        }

        public static bool ContainsAny(string search, params string[] values)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                return true;
            }

            return values.Any(value => value.Contains(search, StringComparison.CurrentCultureIgnoreCase));
        }
    }
}
