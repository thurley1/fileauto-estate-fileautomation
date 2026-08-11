// Borrower screen behaviour.
(function ($) {
    'use strict';

    var borrowerModule = {
        init: function (options) {
            this.options = $.extend({ pageSize: 25, autoRefresh: false }, options || {});
            this.bind();
        },
        bind: function () {
            var self = this;
            $('#BorrowerGrid').on('click', 'tr', function () {
                self.select($(this).data('id'));
            });
        },
        select: function (id) {
            if (!id) { return; }
            $.getJSON('/Handlers/Export.ashx?id=' + encodeURIComponent(id));
        }
    };

    window.BorrowerModule74 = borrowerModule;
}(jQuery));
// rev 115
