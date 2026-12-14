document.addEventListener('alpine:init', () => {
    if (!window.degreesData) return;
    Alpine.data('degrees', () => ({
        query: '',
        openUndergrad: true,
        openGrad: false,
        undergraduates: window.degreesData.undergraduates,
        graduates: window.degreesData.graduates,
    }));
});

$(function () {
    $('#testAcc').accordion({ collapsible: true, heightStyle: 'content' });
    $('#testTab').tabs();
    $('#pepEverything').fadeIn(1000);

    if ($.fn.DataTable) {
        $('#coopTable, #fteTable').DataTable({
            scrollY: '50vh',
            scrollCollapse: true,
            paging: false,
        });
    }

    $('.dialog').removeAttr('hidden').dialog({
        autoOpen: false,
        modal: true,
        create() {
            $(this).dialog('widget').find('.ui-dialog-titlebar-close').attr('aria-label', 'Close');
        },
    });
    $('button[data-role="open-dialog"]').on('click', function () {
        const dialog = document.getElementById(this.dataset.target);
        if (dialog) $(dialog).dialog('open');
    });

    $('.open-modal').on('click', function () {
        $('#course-dialog-title').text(this.dataset.courseTitle);
        $('#course-dialog-description').text(this.dataset.courseDescription || 'No description available.');
        $('#course-dialog').dialog('open');
    });

    if ($.fn.accordion) $('.ui.accordion').accordion();

    const action = document.body.dataset.action?.toLowerCase();
    const activeLink = document.getElementById('nav-' + action);
    if (activeLink) {
        activeLink.classList.add('active');
        activeLink.setAttribute('aria-current', 'page');
    }
});
