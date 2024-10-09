// Insurance screen behaviour.
(function ($) {
    'use strict';

    var insuranceModule = {
        init: function (options) {
            this.options = $.extend({ pageSize: 25, autoRefresh: false }, options || {});
            this.bind();
        },
        bind: function () {
            var self = this;
            $('#InsuranceGrid').on('click', 'tr', function () {
                self.select($(this).data('id'));
            });
        },
        select: function (id) {
            if (!id) { return; }
            $.getJSON('/Handlers/Export.ashx?id=' + encodeURIComponent(id));
        }
    };

    window.InsuranceModule136 = insuranceModule;
}(jQuery));
