// Disbursement screen behaviour.
(function ($) {
    'use strict';

    var disbursementModule = {
        init: function (options) {
            this.options = $.extend({ pageSize: 25, autoRefresh: false }, options || {});
            this.bind();
        },
        bind: function () {
            var self = this;
            $('#DisbursementGrid').on('click', 'tr', function () {
                self.select($(this).data('id'));
            });
        },
        select: function (id) {
            if (!id) { return; }
            $.getJSON('/Handlers/Export.ashx?id=' + encodeURIComponent(id));
        }
    };

    window.DisbursementModule99 = disbursementModule;
}(jQuery));
// rev 64
