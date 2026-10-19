// Property screen behaviour.
(function ($) {
    'use strict';

    var propertyModule = {
        init: function (options) {
            this.options = $.extend({ pageSize: 25, autoRefresh: false }, options || {});
            this.bind();
        },
        bind: function () {
            var self = this;
            $('#PropertyGrid').on('click', 'tr', function () {
                self.select($(this).data('id'));
            });
        },
        select: function (id) {
            if (!id) { return; }
            $.getJSON('/Handlers/Export.ashx?id=' + encodeURIComponent(id));
        }
    };

    window.PropertyModule75 = propertyModule;
}(jQuery));
// rev 125
