function showRequestDetails(id) {
    ClickBtnSimpl('RequestDetailsBtn', id);
}

function GoodsRequestStatusComplete(response) {
    const result = response.responseJSON;
    const ReqRow = 'WaitingReqRow_' + EleValue('RestStatusSi');

    if (result && String(result.success).toUpperCase() === 'OK') {
        MsgFormClose('A');
        AreaHide(ReqRow);
        AreaHide('GeneralReqRow_' + EleValue('RestStatusSi'));
    }
    ShowMsg('انجام دستور', result.message);
    
}
