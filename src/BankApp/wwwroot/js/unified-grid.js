// Unified Grid Management System
// Handles CRUD operations with Kendo Grid and AJAX

class UnifiedGridManager {
    constructor(options) {
        this.gridElement = options.gridElement;
        this.controllerName = options.controllerName;
        this.modelName = options.modelName;
        this.columns = options.columns;
        this.grid = null;
        this.selectedRow = null;
        this.isEditMode = false;
        
        this.init();
    }

    init() {
        this.setupGrid();
        this.setupEventHandlers();
        this.loadData();
    }

    setupGrid() {
        const self = this;
        
        $(this.gridElement).kendoGrid({
            dataSource: {
                transport: {
                    read: {
                        url: `/${this.controllerName}/GetAll`,
                        dataType: "json"
                    }
                },
                pageSize: 20,
                serverPaging: false,
                serverSorting: false,
                serverFiltering: false
            },
            height: 550,
            scrollable: true,
            sortable: true,
            pageable: true,
            filterable: true,
            columns: this.columns,
            dataBound: function(e) {
                self.attachRowClickHandlers();
            }
        });

        this.grid = $(this.gridElement).data('kendoGrid');
    }

    attachRowClickHandlers() {
        const self = this;
        $('tbody tr', this.gridElement).not('.k-norecords').on('click', function() {
            self.selectRow($(this));
        });
    }

    selectRow(row) {
        $('tbody tr', this.gridElement).removeClass('k-selected').css('background-color', '');
        row.addClass('k-selected').css('background-color', '#e7f3ff');
        
        const grid = this.grid;
        const dataItem = grid.dataItem(row);
        this.selectedRow = dataItem;
        this.isEditMode = true;
        
        // Show edit button
        if (typeof updateSelectedRow === 'function') {
            updateSelectedRow(dataItem);
        }
    }

    loadData() {
        if (this.grid) {
            this.grid.dataSource.read();
        }
    }

    openAddModal() {
        this.isEditMode = false;
        this.selectedRow = null;
        
        // Clear form
        $('input, textarea, select').not('[type="hidden"]').each(function() {
            $(this).val('').change();
        });
        
        $('#modalTitle').text(`Add New ${this.modelName}`);
        $('#dataModal').modal('show');
    }

    openEditModal(dataItem) {
        if (!dataItem) {
            alert('Please select a record to edit');
            return;
        }
        
        this.isEditMode = true;
        this.selectedRow = dataItem;
        
        this.populateForm(dataItem);
        $('#modalTitle').text(`Edit ${this.modelName}`);
        $('#dataModal').modal('show');
    }

    populateForm(dataItem) {
        // Override in specific implementations
        for (let key in dataItem) {
            const input = $(`#${key}`);
            if (input.length) {
                if (input.is('select')) {
                    input.val(dataItem[key]).change();
                } else {
                    input.val(dataItem[key]);
                }
            }
        }
    }

    saveData(formData) {
        const self = this;
        const url = this.isEditMode 
            ? `/${this.controllerName}/Update` 
            : `/${this.controllerName}/Create`;

        $.ajax({
            type: this.isEditMode ? 'PUT' : 'POST',
            url: url,
            data: JSON.stringify(formData),
            contentType: 'application/json',
            dataType: 'json',
            success: function(response) {
                if (response.success) {
                    showAlert('success', response.message || 'Operation successful');
                    $('#dataModal').modal('hide');
                    self.loadData();
                } else {
                    showAlert('danger', response.message || 'Operation failed');
                }
            },
            error: function(xhr) {
                const errorMsg = xhr.responseJSON?.message || 'An error occurred';
                showAlert('danger', errorMsg);
            }
        });
    }

    deleteData(id) {
        if (!confirm('Are you sure you want to delete this record?')) return;

        const self = this;
        $.ajax({
            type: 'DELETE',
            url: `/${this.controllerName}/Delete/${id}`,
            contentType: 'application/json',
            success: function(response) {
                if (response.success) {
                    showAlert('success', 'Record deleted successfully');
                    self.loadData();
                } else {
                    showAlert('danger', 'Failed to delete record');
                }
            },
            error: function() {
                showAlert('danger', 'Error deleting record');
            }
        });
    }

    search(searchTerm) {
        if (!this.grid) return;
        
        const dataSource = this.grid.dataSource;
        dataSource.filter({});
        
        if (searchTerm.trim()) {
            const filters = this.columns
                .filter(c => c.searchable !== false)
                .map(c => ({
                    field: c.field,
                    operator: 'contains',
                    value: searchTerm
                }));

            if (filters.length > 0) {
                dataSource.filter({
                    logic: 'or',
                    filters: filters
                });
            }
        }
    }

    export() {
        if (!this.grid) return;
        
        const excelExport = new kendo.ooxml.Workbook({
            sheets: [{
                columns: this.columns.map(c => ({ autoWidth: true, title: c.title })),
                rows: this.grid.dataSource.data().map(item => ({
                    cells: this.columns.map(c => ({
                        value: item[c.field]
                    }))
                }))
            }]
        });

        kendo.saveAs({
            dataURI: excelExport.toDataURL(),
            fileName: `${this.modelName}_${new Date().getTime()}.xlsx`
        });
    }
}

// Utility Functions
function showAlert(type, message) {
    const alertHtml = `<div class="alert alert-${type} alert-dismissible fade show" role="alert">
        ${message}
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    </div>`;
    
    $('#alertContainer').html(alertHtml);
    
    // Auto-hide after 5 seconds
    setTimeout(() => {
        $('.alert').fadeOut(() => $('.alert').remove());
    }, 5000);
}

function formatCurrency(value) {
    return new Intl.NumberFormat('en-IN', {
        style: 'currency',
        currency: 'INR'
    }).format(value);
}

function formatDate(value) {
    if (!value) return '';
    const date = new Date(value);
    return date.toLocaleDateString('en-IN');
}

// Document ready
$(document).ready(function() {
    // Setup common event handlers
    setupCommonEvents();
});

function setupCommonEvents() {
    // Search functionality
    $(document).on('keyup', '#searchInput', function(e) {
        const searchTerm = $(this).val();
        if (window.gridManager) {
            window.gridManager.search(searchTerm);
        }
    });

    // Add button
    $(document).on('click', '#btnAdd', function() {
        if (window.gridManager) {
            window.gridManager.openAddModal();
        }
    });

    // Modal form submission
    $(document).on('click', '#btnModalSave', function(e) {
        e.preventDefault();
        const formData = getFormData();
        if (window.gridManager) {
            window.gridManager.saveData(formData);
        }
    });

    // Cancel button
    $(document).on('click', '#btnModalCancel', function() {
        $('#dataModal').modal('hide');
    });

    // Export button
    $(document).on('click', '#btnExport', function() {
        if (window.gridManager) {
            window.gridManager.export();
        }
    });
}

function getFormData() {
    const formData = {};
    $('#dataForm input, #dataForm textarea, #dataForm select').each(function() {
        const name = $(this).attr('name') || $(this).attr('id');
        if (name && !$(this).is('[type="hidden"]')) {
            formData[name] = $(this).val();
        }
    });
    return formData;
}

// Kendo Grid Column Template Helpers
const gridTemplates = {
    actionColumn: function(dataItem) {
        return `<div class="action-buttons">
            <button class="btn btn-sm btn-edit" onclick="editRow(this)"><i class="bi bi-pencil"></i> Edit</button>
            <button class="btn btn-sm btn-delete" onclick="deleteRow(this)"><i class="bi bi-trash"></i> Delete</button>
        </div>`;
    },

    currencyColumn: function(dataItem) {
        return formatCurrency(dataItem);
    },

    dateColumn: function(dataItem) {
        return formatDate(dataItem);
    },

    statusBadge: function(dataItem) {
        const statusClass = dataItem === 'Active' ? 'success' : 
                           dataItem === 'Inactive' ? 'danger' : 'warning';
        return `<span class="badge bg-${statusClass}">${dataItem}</span>`;
    }
};

// Grid action handlers
function editRow(button) {
    const grid = $(button).closest('[data-role="grid"]').data('kendoGrid');
    const row = $(button).closest('tr');
    const dataItem = grid.dataItem(row);
    
    if (window.gridManager) {
        window.gridManager.openEditModal(dataItem);
    }
}

function deleteRow(button) {
    const grid = $(button).closest('[data-role="grid"]').data('kendoGrid');
    const row = $(button).closest('tr');
    const dataItem = grid.dataItem(row);
    
    if (window.gridManager) {
        window.gridManager.deleteData(dataItem[Object.keys(dataItem)[0]]);
    }
}

function updateSelectedRow(dataItem) {
    // Show update message or highlight selected row
    // Implementation depends on view requirements
}
