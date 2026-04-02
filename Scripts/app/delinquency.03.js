// Delinquency screen behaviour.
(function ($) {
    'use strict';

    var delinquencyModule = {
        init: function (options) {
            this.options = $.extend({ pageSize: 25, autoRefresh: false }, options || {});
            this.bind();
        },
        bind: function () {
            var self = this;
            $('#DelinquencyGrid').on('click', 'tr', function () {
                self.select($(this).data('id'));
            });
        },
        select: function (id) {
            if (!id) { return; }
            $.getJSON('/Handlers/Export.ashx?id=' + encodeURIComponent(id));
        }
    };

    window.DelinquencyModule90 = delinquencyModule;
}(jQuery));
// rev 92
